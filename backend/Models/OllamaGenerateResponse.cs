using System.Text.Json.Serialization;

namespace GenUI.Api.Models;

public sealed class OllamaGenerateResponse
{
    [JsonPropertyName("response")]
    public string Response { get; set; } = string.Empty;
}
