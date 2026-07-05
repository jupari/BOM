using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using ExpenseManager.API;

namespace ExpenseManager.IntegrationTests.Api;

[Collection("Integration Tests")]
public class ExpenseFlowTests : IAsyncLifetime
{
    private readonly WebApplicationFactory<Program> _factory;
    private HttpClient _client;
    private string _employeeToken = string.Empty;
    private string _approverToken = string.Empty;
    private Guid _reportId = Guid.Empty;

    public ExpenseFlowTests()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        await SetupUsers();
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();
        _factory?.Dispose();
        await Task.CompletedTask;
    }

    private async Task SetupUsers()
    {
        var employeeEmail = $"employee-{Guid.NewGuid()}@example.com";
        var approverEmail = $"approver-{Guid.NewGuid()}@example.com";
        var password = "SecurePass123!";

        _employeeToken = await RegisterAndGetToken(employeeEmail, password);
        _approverToken = await RegisterAndGetToken(approverEmail, password);
    }

    private async Task<string> RegisterAndGetToken(string email, string password)
    {
        var registerRequest = new
        {
            name = email.Split('@')[0],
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
        var content = await loginResponse.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(content);
        var root = doc.RootElement;
        root.TryGetProperty("accessToken", out var tokenElement);
        return tokenElement.GetString() ?? string.Empty;
    }

    [Fact]
    public async Task CreateExpense_WithValidData_ReturnsCreated()
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _employeeToken);

        var expenseRequest = new
        {
            category = "Transporte",
            amount = 50000m,
            currency = "COP",
            expenseDate = DateTime.UtcNow.AddDays(-1),
            description = "Taxi al cliente"
        };

        var response = await _client.PostAsJsonAsync("/api/expenses", expenseRequest);

        Assert.True(response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Created);
    }

    [Fact]
    public async Task GetMyReports_WithValidToken_ReturnsReports()
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _employeeToken);

        var response = await _client.GetAsync("/api/expenses/reports?pageNumber=1&pageSize=10");

        Assert.True(response.IsSuccessStatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.NotEmpty(content);
    }

    [Fact]
    public async Task CreateExpense_WithoutToken_ReturnsUnauthorized()
    {
        _client.DefaultRequestHeaders.Authorization = null;

        var expenseRequest = new
        {
            category = "Transporte",
            amount = 50000m,
            currency = "COP",
            expenseDate = DateTime.UtcNow.AddDays(-1),
            description = "Taxi al cliente"
        };

        var response = await _client.PostAsJsonAsync("/api/expenses", expenseRequest);

        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetPendingApprovals_WithApproverToken_ReturnsList()
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _approverToken);

        var response = await _client.GetAsync("/api/approvals/pending?pageNumber=1&pageSize=10");

        Assert.True(response.IsSuccessStatusCode);
    }
}
