using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace TaskManagement.Api.IntegrationTests;

/// <summary>End-to-end tests against SQL Server. Require TASKMANAGEMENT_TEST_SQL.</summary>
public class TasksEndpointTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public TasksEndpointTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<HttpClient> CreateAuthenticatedClientAsync()
    {
        var client = _factory.CreateClient();
        var email = $"{Guid.NewGuid():N}@test.dev";
        using var register = await client.PostAsJsonAsync("/api/auth/register", new { email, password = "Secret123!", full_name = "Test" });
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        using var login = await client.PostAsJsonAsync("/api/auth/login", new { email, password = "Secret123!" });
        var body = await login.Content.ReadFromJsonAsync<JsonObject>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!["access_token"]!.GetValue<string>());
        return client;
    }

    private static string Today => DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    [Fact]
    public async Task Create_ValidTask_Returns201WithLocationAndSnakeCase()
    {
        using var client = await CreateAuthenticatedClientAsync();

        using var response = await client.PostAsJsonAsync("/api/tasks", new { title = "Write tests", due_date = Today });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var body = await response.Content.ReadFromJsonAsync<JsonObject>();
        Assert.Equal(Today, body!["due_date"]!.GetValue<string>());
        Assert.Equal("Pending", body["status"]!.GetValue<string>());
    }

    [Fact]
    public async Task Create_InvalidPayload_Returns400WithSnakeCaseErrors()
    {
        using var client = await CreateAuthenticatedClientAsync();

        using var response = await client.PostAsJsonAsync("/api/tasks", new { title = "   ", due_date = "2000-01-01" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonObject>();
        var errors = body!["errors"]!.AsObject();
        Assert.True(errors.ContainsKey("title"));
        Assert.True(errors.ContainsKey("due_date"));
    }

    [Fact]
    public async Task Get_TaskOfAnotherUser_Returns404()
    {
        using var owner = await CreateAuthenticatedClientAsync();
        using var intruder = await CreateAuthenticatedClientAsync();
        using var created = await owner.PostAsJsonAsync("/api/tasks", new { title = "Private" });

        using var response = await intruder.GetAsync(created.Headers.Location);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_UserIdInBody_IsIgnored()
    {
        using var owner = await CreateAuthenticatedClientAsync();
        using var other = await CreateAuthenticatedClientAsync();

        using var created = await owner.PostAsJsonAsync("/api/tasks", new { title = "Mine", user_id = 999_999 });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        using var ownRead = await owner.GetAsync(created.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, ownRead.StatusCode);
    }

    [Fact]
    public async Task Update_StaleRowVersion_Returns409()
    {
        using var client = await CreateAuthenticatedClientAsync();
        using var created = await client.PostAsJsonAsync("/api/tasks", new { title = "Shared" });
        var task = await created.Content.ReadFromJsonAsync<JsonObject>();
        var location = created.Headers.Location;
        var rowVersion = task!["row_version"]!.GetValue<string>();

        using var first = await client.PutAsJsonAsync(location, new { title = "First", status = "InProgress", row_version = rowVersion });
        using var second = await client.PutAsJsonAsync(location, new { title = "Second", status = "Done", row_version = rowVersion });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        using var client = _factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/auth/login", new { email = "nobody@test.dev", password = "Wrong123!" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var body = JsonSerializer.Deserialize<JsonObject>(await response.Content.ReadAsStringAsync());
        Assert.Equal("Invalid email or password.", body!["detail"]!.GetValue<string>());
    }
}
