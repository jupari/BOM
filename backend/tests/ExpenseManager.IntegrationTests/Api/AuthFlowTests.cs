using System.Text.Json;
using System.Net.Http.Json;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using ExpenseManager.API;

namespace ExpenseManager.IntegrationTests.Api;

[Collection("Integration Tests")]
public class AuthFlowTests : IAsyncLifetime
{
    private readonly WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    public AuthFlowTests()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();
        _factory?.Dispose();
        await Task.CompletedTask;
    }

    [Fact]
    public async Task Register_ValidRequest_ReturnsSuccess()
    {
        var request = new
        {
            name = "Test User",
            email = $"test-{Guid.NewGuid()}@example.com",
            password = "SecurePass123!",
            companyName = "Test Company"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        Assert.True(response.IsSuccessStatusCode, $"Expected success but got {response.StatusCode}");
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsBadRequest()
    {
        var email = $"duplicate-{Guid.NewGuid()}@example.com";

        var registerRequest = new
        {
            name = "Test User",
            email = email,
            password = "SecurePass123!",
            companyName = "Test Company"
        };

        await _client.PostAsJsonAsync("/api/auth/register", registerRequest);

        var duplicateResponse = await _client.PostAsJsonAsync("/api/auth/register", registerRequest);

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, duplicateResponse.StatusCode);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        var email = $"login-test-{Guid.NewGuid()}@example.com";
        var password = "SecurePass123!";

        var registerRequest = new
        {
            name = "Test User",
            email = email,
            password = password,
            companyName = "Test Company"
        };

        await _client.PostAsJsonAsync("/api/auth/register", registerRequest);

        var loginRequest = new
        {
            email = email,
            password = password
        };

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        Assert.True(loginResponse.IsSuccessStatusCode);

        var content = await loginResponse.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(content);
        var root = doc.RootElement;

        Assert.True(root.TryGetProperty("accessToken", out _), "Response should contain accessToken");
        Assert.True(root.TryGetProperty("refreshToken", out _), "Response should contain refreshToken");
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsUnauthorized()
    {
        var email = $"invalid-{Guid.NewGuid()}@example.com";

        var registerRequest = new
        {
            name = "Test User",
            email = email,
            password = "SecurePass123!",
            companyName = "Test Company"
        };

        await _client.PostAsJsonAsync("/api/auth/register", registerRequest);

        var loginRequest = new
        {
            email = email,
            password = "WrongPassword"
        };

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, loginResponse.StatusCode);
    }

    [Fact]
    public async Task Login_InvalidEmail_ReturnsUnauthorized()
    {
        var loginRequest = new
        {
            email = "nonexistent@example.com",
            password = "AnyPassword123!"
        };

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, loginResponse.StatusCode);
    }
}
