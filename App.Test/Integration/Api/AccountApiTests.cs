using System.Net;
using System.Net.Http.Json;
using App.DTO.v1.Identity;
using Microsoft.AspNetCore.Mvc.Testing;

namespace App.Test.Integration.Api;

public class AccountApiTests : IClassFixture<CustomWebAppFactory>
{
    private readonly HttpClient _client;

    public AccountApiTests(CustomWebAppFactory factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task Register_ValidData_ReturnsJwt()
    {
        var registerData = new RegisterInfo
        {
            Email = $"test_{Guid.NewGuid():N}@test.com",
            Password = "Test.1234",
            Firstname = "Test",
            Lastname = "User",
            Role = "trainee"
        };

        var response = await _client.PostAsJsonAsync("/api/v1.0/identity/account/register", registerData);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var jwtResponse = await response.Content.ReadFromJsonAsync<JWTResponse>();
        Assert.NotNull(jwtResponse);
        Assert.NotEmpty(jwtResponse.Jwt);
        Assert.NotEmpty(jwtResponse.RefreshToken);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsBadRequest()
    {
        var email = $"dup_{Guid.NewGuid():N}@test.com";
        var registerData = new RegisterInfo
        {
            Email = email,
            Password = "Test.1234",
            Firstname = "First",
            Lastname = "User",
            Role = "trainee"
        };

        await _client.PostAsJsonAsync("/api/v1.0/identity/account/register", registerData);
        var response = await _client.PostAsJsonAsync("/api/v1.0/identity/account/register", registerData);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsJwt()
    {
        var email = $"login_{Guid.NewGuid():N}@test.com";
        var password = "Test.1234";

        await _client.PostAsJsonAsync("/api/v1.0/identity/account/register", new RegisterInfo
        {
            Email = email, Password = password, Firstname = "A", Lastname = "B", Role = "trainee"
        });

        var response = await _client.PostAsJsonAsync("/api/v1.0/identity/account/login",
            new LoginInfo { Email = email, Password = password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var jwtResponse = await response.Content.ReadFromJsonAsync<JWTResponse>();
        Assert.NotNull(jwtResponse);
        Assert.NotEmpty(jwtResponse.Jwt);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsNotFound()
    {
        var email = $"bad_{Guid.NewGuid():N}@test.com";
        await _client.PostAsJsonAsync("/api/v1.0/identity/account/register", new RegisterInfo
        {
            Email = email, Password = "Test.1234", Firstname = "A", Lastname = "B", Role = "trainee"
        });

        var response = await _client.PostAsJsonAsync("/api/v1.0/identity/account/login",
            new LoginInfo { Email = email, Password = "WrongPassword" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
