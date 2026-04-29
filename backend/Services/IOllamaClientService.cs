using GenUI.Api.Models;

namespace GenUI.Api.Services;

public interface IOllamaClientService
{
    Task<GeneratedComponentDto> GenerateAsync(string userPrompt, string? sessionId, CancellationToken cancellationToken);
    Task<GeneratedComponentDto> EditAsync(string sessionId, string editPrompt, CancellationToken cancellationToken);
}
