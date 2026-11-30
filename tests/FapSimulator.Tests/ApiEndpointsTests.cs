using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FapSimulator.Tests;

public sealed class ApiEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> factory;

    public ApiEndpointsTests(WebApplicationFactory<Program> factory)
    {
        this.factory = factory.WithWebHostBuilder(builder =>
            builder.UseSetting("Fap:ApiKey", "integration-test-key"));
    }

    [Fact]
    public async Task GetEndpoints_WhenStudentExists_ReturnSeparatedProfileAndAcademicData()
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Api-Key", "integration-test-key");

        using var profileResponse = await client.GetAsync(
            "/api/v1/students/HE181326");
        Assert.Equal(HttpStatusCode.OK, profileResponse.StatusCode);
        using var profile = JsonDocument.Parse(await profileResponse.Content.ReadAsStringAsync());
        Assert.Equal("HE181326", profile.RootElement.GetProperty("rollNumber").GetString());
        Assert.Equal("longnhhe181326@fpt.edu.vn", profile.RootElement.GetProperty("studentEmail").GetString());
        Assert.False(profile.RootElement.TryGetProperty("academicSummary", out _));

        using var academicResponse = await client.GetAsync(
            "/api/v1/students/HE181326/academic-record");
        Assert.Equal(HttpStatusCode.OK, academicResponse.StatusCode);
        using var academic = JsonDocument.Parse(await academicResponse.Content.ReadAsStringAsync());
        Assert.Equal(3.51m, academic.RootElement
            .GetProperty("academicSummary")
            .GetProperty("currentGpa")
            .GetDecimal());
        Assert.Equal(3, academic.RootElement.GetProperty("semesters").GetArrayLength());
    }

    [Fact]
    public async Task GetProfile_WhenApiKeyIsMissing_ReturnsUnauthorized()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(
            "/api/v1/students/HE181326");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("longnhhe181326@fpt.edu.vn", "FEID-STU-HE181326", "HE181326")]
    [InlineData("candidate.01@seed3.local", "FEID-STU-HE190001", "HE190001")]
    [InlineData("lab01.pm01@seed3.local", "FEID-STU-HE170101", "HE170101")]
    public async Task Search_WhenStudentExists_ReturnsMatchingFapStudentIdentity(
        string email,
        string expectedFeidId,
        string expectedRollNumber)
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(
            $"/api/fap/search?query={Uri.EscapeDataString(email)}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var person = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(expectedFeidId, person.RootElement.GetProperty("feidId").GetString());
        Assert.Equal("Student", person.RootElement.GetProperty("personType").GetString());
        Assert.Equal(expectedRollNumber, person.RootElement.GetProperty("rollNumber").GetString());
    }

    [Theory]
    [InlineData("long110604@gmail.com")]
    [InlineData("system.admin@seed3.local")]
    [InlineData("lab01.manager@seed3.local")]
    [InlineData("CB0001")]
    public async Task Search_WhenStaffQueried_ReturnsNotFound(string query)
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(
            $"/api/fap/search?query={Uri.EscapeDataString(query)}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
