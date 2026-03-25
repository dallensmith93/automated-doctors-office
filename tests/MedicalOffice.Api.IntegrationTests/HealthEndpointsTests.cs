using System.Net;
using Xunit;

namespace MedicalOffice.Api.IntegrationTests;

public sealed class HealthEndpointsTests : IClassFixture<DoctorApiWebApplicationFactory>
{
    private readonly DoctorApiWebApplicationFactory _factory;

    public HealthEndpointsTests(DoctorApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task LiveHealthEndpointReturnsOk()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ReadyHealthEndpointReturnsResponseWithoutCrashing()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/health/ready");

        Assert.Contains(response.StatusCode, new[] { HttpStatusCode.OK, HttpStatusCode.ServiceUnavailable });
    }
}
