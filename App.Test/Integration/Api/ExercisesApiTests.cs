using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using App.DTO.v1;
using App.DTO.v1.Identity;
using Microsoft.AspNetCore.Mvc.Testing;

namespace App.Test.Integration.Api;

public class ExercisesApiTests : IClassFixture<CustomWebAppFactory>
{
    private readonly HttpClient _client;

    public ExercisesApiTests(CustomWebAppFactory factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    private async Task<string> GetJwtTokenAsync(string role = "trainee")
    {
        var email = $"user_{Guid.NewGuid():N}@test.com";
        var response = await _client.PostAsJsonAsync("/api/v1.0/identity/account/register", new RegisterInfo
        {
            Email = email,
            Password = "Test.1234",
            Firstname = "Test",
            Lastname = "User",
            Role = role
        });
        response.EnsureSuccessStatusCode();
        var jwt = await response.Content.ReadFromJsonAsync<JWTResponse>();
        return jwt!.Jwt;
    }

    [Fact]
    public async Task GetExercises_Authenticated_ReturnsOk()
    {
        var token = await GetJwtTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/v1.0/exercises");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var exercises = await response.Content.ReadFromJsonAsync<IEnumerable<ExerciseDto>>();
        Assert.NotNull(exercises);
    }

    [Fact]
    public async Task GetExercises_Unauthenticated_ReturnsUnauthorized()
    {
        _client.DefaultRequestHeaders.Authorization = null;
        var response = await _client.GetAsync("/api/v1.0/exercises");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetExercise_NonExistentId_ReturnsNotFound()
    {
        var token = await GetJwtTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync($"/api/v1.0/exercises/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
