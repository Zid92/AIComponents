using GenUI.Api.Models;
using GenUI.Api.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GenUI.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class GenerateController : ControllerBase
{
    private readonly IOllamaClientService _ollamaClientService;
    private readonly ILogger<GenerateController> _logger;

    public GenerateController(IOllamaClientService ollamaClientService, ILogger<GenerateController> logger)
    {
        _ollamaClientService = ollamaClientService;
        _logger = logger;
    }

    [HttpPost("generate")]
    public async Task<ActionResult<GeneratedComponentDto>> Generate([FromBody] GenerateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _ollamaClientService.GenerateAsync(request.UserPrompt, null, cancellationToken);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return ValidationProblem(title: "Invalid request", detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Unable to reach Ollama.");
            return Problem(title: "Ollama unavailable", detail: ex.Message, statusCode: StatusCodes.Status502BadGateway);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Model output validation failed.");
            return Problem(
                title: "Model output validation failed",
                detail: ex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while generating component.");
            return Problem(title: "Generation failed", detail: ex.Message, statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPost("edit")]
    public async Task<ActionResult<GeneratedComponentDto>> Edit([FromBody] EditRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _ollamaClientService.EditAsync(request.SessionId, request.EditPrompt, cancellationToken);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return ValidationProblem(title: "Invalid request", detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Unable to reach Ollama.");
            return Problem(title: "Ollama unavailable", detail: ex.Message, statusCode: StatusCodes.Status502BadGateway);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Model output validation failed.");
            return Problem(
                title: "Model output validation failed",
                detail: ex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while editing component.");
            return Problem(title: "Edit failed", detail: ex.Message, statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
