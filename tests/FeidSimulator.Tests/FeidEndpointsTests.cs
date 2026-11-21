using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FeidSimulator.Tests;

public sealed class FeidEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> factory;

    public FeidEndpointsTests(WebApplicationFactory<Program> factory)
    {
        this.factory = factory;
    }

    [Theory]
    [InlineData("/feid/index.html")]
    [InlineData("/feid/config")]
    public async Task PublicFeidEndpoints_WhenRequested_ReturnOk(string path)
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
