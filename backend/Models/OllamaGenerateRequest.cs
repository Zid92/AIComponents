namespace GenUI.Api.Models;

public sealed class OllamaGenerateRequest
{
    public string Model { get; set; } = "Randomblock1/nemotron-nano:8b";
    public string Prompt { get; set; } = string.Empty;
    public string System { get; set; } = string.Empty;
    public bool Stream { get; set; } = false;
    public string Format { get; set; } = "json";
}
