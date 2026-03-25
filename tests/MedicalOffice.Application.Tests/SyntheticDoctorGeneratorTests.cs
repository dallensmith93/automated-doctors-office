using MedicalOffice.Infrastructure.Doctors;
using Xunit;

namespace MedicalOffice.Application.Tests;

public sealed class SyntheticDoctorGeneratorTests
{
    [Fact]
    public void Generate_is_deterministic_for_seed_and_count()
    {
        var generator = new SyntheticDoctorGenerator();

        var first = generator.Generate(12345, 4);
        var second = generator.Generate(12345, 4);

        Assert.Equal(4, first.Count);
        Assert.Equal(4, second.Count);
        Assert.Equal(first.Select(doctor => doctor.SyntheticProfileCode), second.Select(doctor => doctor.SyntheticProfileCode));
        Assert.Equal(first.Select(doctor => doctor.DisplayName), second.Select(doctor => doctor.DisplayName));
        Assert.All(first, doctor =>
        {
            Assert.True(doctor.IsSynthetic);
            Assert.False(string.IsNullOrWhiteSpace(doctor.Specialty));
            Assert.True(doctor.DailyCapacity > 0);
        });
    }

    [Fact]
    public void CreateReferenceDoctors_returns_at_least_twelve_seeded_clinicians()
    {
        var generator = new SyntheticDoctorGenerator();

        var doctors = generator.CreateReferenceDoctors();

        Assert.True(doctors.Count >= 12);
        Assert.Contains(doctors, doctor => doctor.Specialty == "Primary Care");
        Assert.Contains(doctors, doctor => doctor.Specialty == "Cardiology");
        Assert.All(doctors, doctor => Assert.True(doctor.IsSynthetic));
    }
}
