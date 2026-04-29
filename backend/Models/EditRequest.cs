namespace GenUI.Api.Models;

public sealed class EditRequest
{
    public string SessionId { get; set; } = string.Empty;
    public string EditPrompt { get; set; } = string.Empty;
}
