using System.Net;
using System.Net.Http.Json;
using MedicalOffice.Application.Doctors;
using Xunit;

namespace MedicalOffice.Api.IntegrationTests;

public sealed class DoctorsControllerTests : IClassFixture<DoctorApiWebApplicationFactory>
{
    private readonly DoctorApiWebApplicationFactory _factory;

    public DoctorsControllerTests(DoctorApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetDoctors_returns_seeded_reference_doctors()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/doctors");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<DoctorListResult>();
        Assert.NotNull(payload);
        Assert.True(payload!.TotalCount >= 12);
        Assert.NotEmpty(payload.Items);
        Assert.All(payload.Items, doctor => Assert.True(doctor.IsSynthetic));
        Assert.Contains(payload.Items, doctor => doctor.Specialty is "Primary Care" or "Cardiology");
    }

    [Fact]
    public async Task GetDoctor_returns_detail_for_seeded_doctor()
    {
        var client = _factory.CreateClient();

        var list = await client.GetFromJsonAsync<DoctorListResult>("/api/doctors");
        Assert.NotEmpty(list!.Items);
        var doctorId = list!.Items[0].Id;

        var response = await client.GetAsync($"/api/doctors/{doctorId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<DoctorDetailDto>();
        Assert.NotNull(payload);
        Assert.True(payload!.IsSynthetic);
        Assert.NotEmpty(payload.ScheduleTemplates);
        Assert.NotEmpty(payload.ReferralPatterns);
    }

    [Fact]
    public async Task PostGenerate_returns_deterministic_doctors_and_persists_them()
    {
        var client = _factory.CreateClient();
        var request = new DoctorGenerationRequest { Seed = 98765, Count = 3 };

        var firstResponse = await client.PostAsJsonAsync("/api/doctors/generate", request);

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);

        var firstPayload = await firstResponse.Content.ReadFromJsonAsync<DoctorGenerationResult>();
        Assert.NotNull(firstPayload);
        Assert.Equal(3, firstPayload!.Doctors.Count);
        Assert.All(firstPayload.Doctors, doctor => Assert.True(doctor.IsSynthetic));

        var secondResponse = await client.PostAsJsonAsync("/api/doctors/generate", request);
        var secondPayload = await secondResponse.Content.ReadFromJsonAsync<DoctorGenerationResult>();

        Assert.NotNull(secondPayload);
        Assert.Equal(
            firstPayload.Doctors.Select(doctor => doctor.SyntheticProfileCode),
            secondPayload!.Doctors.Select(doctor => doctor.SyntheticProfileCode));
    }
}
