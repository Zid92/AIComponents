using System.Text.Json.Serialization;

namespace GenUI.Api.Models;

public sealed class GeneratedComponentDto
{
    [JsonPropertyName("component_name")]
    public string ComponentName { get; set; } = string.Empty;

    [JsonPropertyName("html")]
    public string Html { get; set; } = string.Empty;

    [JsonPropertyName("explanation")]
    public string Explanation { get; set; } = string.Empty;

    [JsonPropertyName("sessionId")]
    public string SessionId { get; set; } = string.Empty;
}
