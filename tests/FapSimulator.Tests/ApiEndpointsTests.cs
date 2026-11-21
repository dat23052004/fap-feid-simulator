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
            "/api/v1/students/SE180001");
        Assert.Equal(HttpStatusCode.OK, profileResponse.StatusCode);
        using var profile = JsonDocument.Parse(await profileResponse.Content.ReadAsStringAsync());
        Assert.Equal("SE180001", profile.RootElement.GetProperty("rollNumber").GetString());
        Assert.False(profile.RootElement.TryGetProperty("academicSummary", out _));

        using var academicResponse = await client.GetAsync(
            "/api/v1/students/SE180001/academic-record");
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
            "/api/v1/students/SE180001");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("datdthe181500@fpt.edu.vn", "FEID-STAFF-CB0001", "Staff", "CB0001")]
    [InlineData("quynvhe182531@fpt.edu.vn", "FEID-STAFF-CB0002", "Staff", "CB0002")]
    [InlineData("longnhhe181326@fpt.edu.vn", "FEID-STAFF-CB0003", "Staff", "CB0003")]
    [InlineData("tunglddhe181851@fpt.edu.vn", "FEID-STU-HE181851", "Student", "HE181851")]
    public async Task Search_WhenLinkedTestAccountExists_ReturnsMatchingFapIdentity(
        string email,
        string expectedFeidId,
        string expectedPersonType,
        string expectedInstitutionId)
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(
            $"/api/fap/search?query={Uri.EscapeDataString(email)}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var person = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(expectedFeidId, person.RootElement.GetProperty("feidId").GetString());
        Assert.Equal(expectedPersonType, person.RootElement.GetProperty("personType").GetString());
        var actualInstitutionId = expectedPersonType == "Student"
            ? person.RootElement.GetProperty("rollNumber").GetString()
            : person.RootElement.GetProperty("staffCode").GetString();
        Assert.Equal(expectedInstitutionId, actualInstitutionId);
    }
}
