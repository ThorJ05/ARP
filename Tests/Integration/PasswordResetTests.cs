using System.Net;
using System.Net.Http.Json;
using BusinessEsbjerg.Holiday.Api.Endpoints;

namespace BusinessEsbjerg.Holiday.Tests.Integration;

// The system owner gives an employee a new password. These tests use Dan, so no other test is affected.
[Collection(ApiCollection.Name)]
public class PasswordResetTests(ApiFactory api)
{
    private static async Task<Guid> IdOf(HttpClient client, string email)
    {
        var employees = await client.GetFromJsonAsync<List<EmployeeResponse>>("/api/employees");
        return employees!.Single(e => e.Email == email).Id;
    }

    [Fact]
    public async Task New_password_works()
    {
        // Arrange
        var owner = await api.LoggedInAs(TestUsers.SystemOwner);
        var dan = await IdOf(owner, TestUsers.Dan);
        const string newPassword = "A new password 2026";

        // Act
        var reset = await owner.PutAsJsonAsync($"/api/employees/{dan}/password", new ResetPasswordRequest(newPassword));

        // Assert: the new password works and the old one doesn't
        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);
        var client = api.CreateClient();
        var withNew = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(TestUsers.Dan, newPassword));
        var withOld = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(TestUsers.Dan, TestUsers.Password));
        Assert.Equal(HttpStatusCode.OK, withNew.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, withOld.StatusCode);
    }

    [Fact]
    public async Task Accountant_cant_reset()
    {
        // Arrange
        var accountant = await api.LoggedInAs(TestUsers.Accountant);
        var dan = await IdOf(accountant, TestUsers.Dan);

        // Act
        var response = await accountant.PutAsJsonAsync($"/api/employees/{dan}/password",
            new ResetPasswordRequest("A new password 2026"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Short_password_gives_400()
    {
        // Arrange
        var owner = await api.LoggedInAs(TestUsers.SystemOwner);
        var dan = await IdOf(owner, TestUsers.Dan);

        // Act
        var response = await owner.PutAsJsonAsync($"/api/employees/{dan}/password", new ResetPasswordRequest("short"));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
