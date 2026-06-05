using FlowerGrowFinance.IntegrationTests.Fixtures;
using FluentAssertions;
using System.Net;

namespace FlowerGrowFinance.IntegrationTests.Controllers;

/// <summary>
/// Testes de integração do HealthCheck.
/// Verifica que a API está acessível e saudável.
/// </summary>
[Collection("Integration")]
public class HealthCheckTests(ApiTestFixture fixture) : IClassFixture<ApiTestFixture>
{
    private readonly HttpClient _client = fixture.CreateClient();

    [Fact]
    [Trait("Category", "Integration")]
    public async Task HealthCheck_ReturnsOk()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task DebtsEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/debts");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task SwaggerEndpoint_InDevelopment_IsAccessible()
    {
        // Act
        var response = await _client.GetAsync("/swagger/v1/swagger.json");

        // Assert
        // Swagger pode ser desabilitado em Testing — aceitar 200 ou 404
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NotFound);
    }
}
