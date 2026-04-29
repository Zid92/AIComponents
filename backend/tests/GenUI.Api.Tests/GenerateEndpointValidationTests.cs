using System.Threading.Tasks;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace GenUI.Api.Tests;

public sealed class GenerateEndpointValidationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public GenerateEndpointValidationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ReturnsBadRequestWhenPromptIsEmpty()
    {
        using var client = _factory.CreateClient();
        using var response = await client.PostAsJsonAsync("/api/generate", new { userPrompt = "" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
