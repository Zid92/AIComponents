using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using GenUI.Api.Models;

namespace GenUI.Api.Services;

public sealed class OllamaClientService : IOllamaClientService
{
    private const int PromptMaxLength = 2000;
    private const string ModelName = "Randomblock1/nemotron-nano:8b";
    private const string DefaultInlineSvg = "<svg class=\"h-4 w-4\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\"><path d=\"M5 12h14M12 5l7 7-7 7\"/></svg>";
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConversationStore _conversationStore;
    private readonly ILogger<OllamaClientService> _logger;

    public OllamaClientService(
        IHttpClientFactory httpClientFactory,
        IConversationStore conversationStore,
        ILogger<OllamaClientService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _conversationStore = conversationStore;
        _logger = logger;
    }

    public async Task<GeneratedComponentDto> GenerateAsync(string userPrompt, string? sessionId, CancellationToken cancellationToken)
    {
        ValidatePrompt(userPrompt, "userPrompt");
        var resolvedSessionId = string.IsNullOrWhiteSpace(sessionId) ? Guid.NewGuid().ToString("N") : sessionId;
        var generated = await RequestWithRetryAsync(
            userPrompt,
            BuildGenerateSystemPrompt(strictMode: false),
            BuildGenerateSystemPrompt(strictMode: true),
            cancellationToken);
        generated.SessionId = resolvedSessionId;

        _conversationStore.AppendMessage(resolvedSessionId, new ConversationMessage
        {
            Role = "user",
            Content = userPrompt
        });
        _conversationStore.AppendMessage(resolvedSessionId, new ConversationMessage
        {
            Role = "assistant",
            Content = generated.Html
        });

        return generated;
    }

    public async Task<GeneratedComponentDto> EditAsync(string sessionId, string editPrompt, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
        {
            throw new ArgumentException("sessionId is required", nameof(sessionId));
        }

        ValidatePrompt(editPrompt, "editPrompt");

        var history = _conversationStore.GetMessages(sessionId);
        var latestHtml = GetLatestAssistantHtml(history);
        if (string.IsNullOrWhiteSpace(latestHtml))
        {
            throw new JsonException("No component to edit in current session. Generate first.");
        }

        var historyText = BuildHistoryPrompt(history);
        var userPrompt = BuildEditPrompt(latestHtml, editPrompt, historyText);

        var generated = await RequestWithRetryAsync(
            userPrompt,
            BuildEditSystemPrompt(strictMode: false),
            BuildEditSystemPrompt(strictMode: true),
            cancellationToken);
        generated.SessionId = sessionId;

        _conversationStore.AppendMessage(sessionId, new ConversationMessage
        {
            Role = "user",
            Content = editPrompt
        });
        _conversationStore.AppendMessage(sessionId, new ConversationMessage
        {
            Role = "assistant",
            Content = generated.Html
        });

        return generated;
    }

    private async Task<GeneratedComponentDto> RequestWithRetryAsync(
        string userPrompt,
        string systemPrompt,
        string strictSystemPrompt,
        CancellationToken cancellationToken)
    {
        var normalizedPrompt = NormalizeUserPrompt(userPrompt);
        try
        {
            return await RequestCoreAsync(normalizedPrompt, systemPrompt, cancellationToken);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Initial parse failed. Retrying with strict system prompt.");
            try
            {
                return await RequestCoreAsync(normalizedPrompt, strictSystemPrompt, cancellationToken);
            }
            catch (JsonException strictEx)
            {
                _logger.LogWarning(strictEx, "Strict retry failed. Returning validation error.");
                throw new JsonException("Model could not generate a valid component for this prompt. Please refine prompt and try again.", strictEx);
            }
        }
    }

    private async Task<GeneratedComponentDto> RequestCoreAsync(string userPrompt, string systemPrompt, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.Timeout = TimeSpan.FromSeconds(60);

        var request = new
        {
            model = ModelName,
            prompt = userPrompt,
            system = systemPrompt,
            stream = false,
            format = new
            {
                type = "object",
                properties = new
                {
                    component_name = new { type = "string" },
                    html = new { type = "string" },
                    explanation = new { type = "string" }
                },
                required = new[] { "component_name", "html", "explanation" }
            }
        };

        using var response = await client.PostAsJsonAsync("http://localhost:11434/api/generate", request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(JsonOptions, cancellationToken);
        if (payload is null || string.IsNullOrWhiteSpace(payload.Response))
        {
            throw new JsonException("Ollama response payload is empty.");
        }

        var generated = ParseGeneratedComponent(payload.Response);
        generated.ComponentName = SanitizeComponentName(generated.ComponentName);
        generated.Html = NormalizeGeneratedHtml(generated.Html);
        ValidateGeneratedHtml(generated.Html);
        return generated;
    }

    private static string BuildGenerateSystemPrompt(bool strictMode)
    {
        var strictAddendum = strictMode
            ? "Return strictly valid minified JSON. If uncertain, still output valid JSON with non-empty strings."
            : string.Empty;

        return $"""
                You are a Senior Frontend Developer expert in Tailwind CSS and HTML.
                Your task is to generate a UI component code based on user description.
                Return ONLY a JSON object with keys: 'component_name', 'html' (containing all classes), and 'explanation'.
                Do not write any markdown code blocks or conversational text. Use only Tailwind utility classes.
                The 'html' value must be a single valid HTML snippet for direct rendering.
                Do not use external/local image files like icon.png; if an icon is needed, use inline SVG.
                Prefer semantic structure and include all requested elements.
                Use the same language as user input.
                {strictAddendum}
                """;
    }

    private static string BuildEditSystemPrompt(bool strictMode)
    {
        var strictAddendum = strictMode
            ? "Return strictly valid minified JSON. Keep all required requested changes and preserve compatible structure."
            : string.Empty;

        return $"""
                You are a Senior Frontend Developer expert in Tailwind CSS and HTML.
                You will receive current HTML component and an edit instruction.
                Update the existing component according to the instruction.
                Return ONLY a JSON object with keys: 'component_name', 'html', and 'explanation'.
                Do not return markdown or conversational text.
                Keep output renderable as a single HTML snippet.
                Use inline SVG for icons instead of external image paths.
                Use the same language as user input.
                {strictAddendum}
                """;
    }

    private static GeneratedComponentDto ParseGeneratedComponent(string rawResponse)
    {
        var json = ExtractJsonObject(rawResponse);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        var componentName = ReadFirstString(root, "component_name", "componentName", "name", "title");
        var html = ReadFirstString(root, "html", "code", "markup");
        var explanation = ReadFirstString(root, "explanation", "description", "notes");

        if (string.IsNullOrWhiteSpace(componentName) ||
            string.IsNullOrWhiteSpace(html) ||
            string.IsNullOrWhiteSpace(explanation))
        {
            throw new JsonException("Generated component JSON does not contain required keys.");
        }

        return new GeneratedComponentDto
        {
            ComponentName = componentName,
            Html = html,
            Explanation = explanation
        };
    }

    private static string ReadFirstString(JsonElement root, params string[] keys)
    {
        foreach (var key in keys)
        {
            if (root.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String)
            {
                var text = value.GetString();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text;
                }
            }
        }

        return string.Empty;
    }

    private static string ExtractJsonObject(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return raw;
        }

        var trimmed = raw.Trim();
        if (trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            var firstBrace = trimmed.IndexOf('{');
            var lastBrace = trimmed.LastIndexOf('}');
            if (firstBrace >= 0 && lastBrace > firstBrace)
            {
                return trimmed[firstBrace..(lastBrace + 1)];
            }
        }

        return trimmed;
    }

    private static string BuildHistoryPrompt(IReadOnlyList<ConversationMessage> history)
    {
        if (history.Count == 0)
        {
            return "No previous history.";
        }

        var sb = new StringBuilder();
        foreach (var message in history)
        {
            sb.AppendLine($"{message.Role}: {message.Content}");
        }

        return sb.ToString();
    }

    private static string BuildEditPrompt(string latestHtml, string editPrompt, string historyText)
    {
        return $"""
                Current component HTML:
                {latestHtml}

                Edit instruction:
                {editPrompt}

                Recent context:
                {historyText}
                """;
    }

    private static void ValidatePrompt(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{name} is required", name);
        }

        if (value.Length > PromptMaxLength)
        {
            throw new ArgumentException($"{name} exceeds {PromptMaxLength} characters", name);
        }
    }

    private static void ValidateGeneratedHtml(string html)
    {
        if (string.IsNullOrWhiteSpace(html) || !html.Contains('<'))
        {
            throw new JsonException("Generated html is empty or invalid.");
        }

        var loweredHtml = html.ToLowerInvariant();

        if (loweredHtml.Contains("```") ||
            loweredHtml.Contains("import ") ||
            loweredHtml.Contains("usestate("))
        {
            throw new JsonException("Generated html contains forbidden patterns.");
        }

        if (loweredHtml.Contains("<img"))
        {
            throw new JsonException("Generated html must not use external/local images.");
        }

        if (loweredHtml.Contains("<!doctype") ||
            loweredHtml.Contains("<html") ||
            loweredHtml.Contains("<head") ||
            loweredHtml.Contains("<body") ||
            loweredHtml.Contains("<script"))
        {
            throw new JsonException("Generated html must be a component snippet, not full page document.");
        }

        var hasMeaningfulTag = Regex.IsMatch(
            loweredHtml,
            "<(div|section|article|button|form|nav|ul|li|table|input|textarea|select|a|p|h1|h2|h3)\\b",
            RegexOptions.IgnoreCase);

        if (!hasMeaningfulTag)
        {
            throw new JsonException("Generated html does not contain meaningful component tags.");
        }

        // Keep validation permissive enough for varied user phrasing and model outputs.
    }

    private static string SanitizeComponentName(string componentName)
    {
        var normalized = componentName ?? string.Empty;
        normalized = Regex.Replace(normalized, "<[^>]*>", string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return "Generated Component";
        }

        return normalized.Length > 80 ? normalized[..80] : normalized;
    }

    private static string NormalizeGeneratedHtml(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return html;
        }

        var normalized = html;

        // Decode common escaped control sequences that otherwise render as literal "\n".
        normalized = normalized
            .Replace("\\r\\n", "\n", StringComparison.Ordinal)
            .Replace("\\n", "\n", StringComparison.Ordinal)
            .Replace("\\t", "  ", StringComparison.Ordinal);

        // Common malformed SVG attribute produced by local models.
        normalized = normalized.Replace("width=\"1.8rem height=\"1.2rem\"", "width=\"1.8rem\" height=\"1.2rem\"", StringComparison.OrdinalIgnoreCase);

        // Replace JSX icon placeholders with real inline SVG.
        normalized = Regex.Replace(normalized, @"\{?\s*Icon\s*\}?", DefaultInlineSvg, RegexOptions.IgnoreCase);
        normalized = Regex.Replace(normalized, @"<\s*Icon[^>]*\/\s*>", DefaultInlineSvg, RegexOptions.IgnoreCase);

        // If SVG contains placeholder content, replace full SVG with a safe one.
        normalized = Regex.Replace(
            normalized,
            @"<svg\b[^>]*>[\s\S]*?(?:\{[^}]*icon[^}]*\}|icon\s*name|<\s*icon[^>]*>)[\s\S]*?<\/svg>",
            DefaultInlineSvg,
            RegexOptions.IgnoreCase);

        // Replace malformed SVG path payloads with a known-good icon.
        if (Regex.IsMatch(normalized, @"<path\b[^>]*d=""[^""]*[^MmLlHhVvCcSsQqTtAaZz0-9,\.\-\s][^""]*""", RegexOptions.IgnoreCase))
        {
            normalized = Regex.Replace(normalized, @"<svg\b[^>]*>[\s\S]*?<\/svg>", DefaultInlineSvg, RegexOptions.IgnoreCase);
        }

        return normalized;
    }

    private static string NormalizeUserPrompt(string prompt)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            return prompt;
        }

        return prompt
            .Replace("“", "\"", StringComparison.Ordinal)
            .Replace("”", "\"", StringComparison.Ordinal)
            .Replace("‘", "'", StringComparison.Ordinal)
            .Replace("’", "'", StringComparison.Ordinal)
            .Replace("—", "-", StringComparison.Ordinal)
            .Replace("–", "-", StringComparison.Ordinal)
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Trim();
    }

    private static string? GetLatestAssistantHtml(IReadOnlyList<ConversationMessage> history)
    {
        for (var i = history.Count - 1; i >= 0; i--)
        {
            var message = history[i];
            if (message.Role == "assistant" && !string.IsNullOrWhiteSpace(message.Content))
            {
                return message.Content;
            }
        }

        return null;
    }
}
