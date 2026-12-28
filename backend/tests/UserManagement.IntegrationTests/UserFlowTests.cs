using System.Net;
using System.Net.Http.Json;

namespace UserManagement.IntegrationTests;

public sealed class UserFlowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Password = "1";

    [Fact]
    public async Task Parallel_registrations_with_same_email_create_one_user()
    {
        var client = factory.CreateClient();
        var attempts = Enumerable.Range(0, 10).Select(number =>
            RegisterAsync(client, number % 2 == 0 ? "race@test.com" : "RACE@test.com"));

        var responses = await Task.WhenAll(attempts);

        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(9, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task Unverified_user_can_sign_in_and_see_the_table()
    {
        var client = await CreateSignedInClientAsync("unverified@test.com");

        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task User_who_blocked_himself_loses_access_on_next_request()
    {
        var client = await CreateSignedInClientAsync("self-block@test.com");
        var me = await GetMeAsync(client);

        await client.PostAsJsonAsync("/api/users/block", new { ids = new[] { me.Id } });
        var nextRequest = await client.GetAsync("/api/users");
        var nextLogin = await LoginAsync(client, "self-block@test.com");

        Assert.Equal(HttpStatusCode.Unauthorized, nextRequest.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, nextLogin.StatusCode);
    }

    [Fact]
    public async Task Deleted_user_can_register_again()
    {
        var client = await CreateSignedInClientAsync("deleted@test.com");
        var me = await GetMeAsync(client);

        await client.PostAsJsonAsync("/api/users/delete", new { ids = new[] { me.Id } });
        var response = await RegisterAsync(client, "deleted@test.com");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Confirmation_link_activates_user()
    {
        var client = await CreateSignedInClientAsync("confirm@test.com");

        await ConfirmAsync(client, "confirm@test.com");

        Assert.Equal("active", (await GetMeAsync(client)).Status);
    }

    [Fact]
    public async Task Confirmation_link_does_not_unblock_user()
    {
        var admin = await CreateSignedInClientAsync("admin@test.com");
        var victim = await CreateSignedInClientAsync("blocked@test.com");
        var victimId = (await GetMeAsync(victim)).Id;

        await admin.PostAsJsonAsync("/api/users/block", new { ids = new[] { victimId } });
        await ConfirmAsync(victim, "blocked@test.com");

        var users = await admin.GetFromJsonAsync<List<UserResponse>>("/api/users");
        Assert.Equal("blocked", users!.Single(user => user.Id == victimId).Status);
    }

    private async Task<HttpClient> CreateSignedInClientAsync(string email)
    {
        var client = factory.CreateClient();
        await RegisterAsync(client, email);
        (await LoginAsync(client, email)).EnsureSuccessStatusCode();
        return client;
    }

    private static Task<HttpResponseMessage> RegisterAsync(HttpClient client, string email)
    {
        return client.PostAsJsonAsync(
            "/api/auth/register",
            new { name = "Test User", email, password = Password });
    }

    private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string email)
    {
        return client.PostAsJsonAsync("/api/auth/login", new { email, password = Password });
    }

    private async Task ConfirmAsync(HttpClient client, string email)
    {
        var token = factory.Emails.GetToken(email);
        var response = await client.PostAsJsonAsync("/api/auth/confirm-email", new { token });
        response.EnsureSuccessStatusCode();
    }

    private static async Task<UserResponse> GetMeAsync(HttpClient client)
    {
        return (await client.GetFromJsonAsync<UserResponse>("/api/auth/me"))!;
    }

    private sealed record UserResponse(Guid Id, string Status);
}