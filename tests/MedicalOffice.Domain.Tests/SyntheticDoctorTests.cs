using MedicalOffice.Domain.Doctors;
using Xunit;

namespace MedicalOffice.Domain.Tests;

public sealed class SyntheticDoctorTests
{
    [Fact]
    public void Create_populates_expected_values_and_marks_doctor_synthetic()
    {
        var doctor = SyntheticDoctor.Create(
            id: Guid.NewGuid(),
            displayName: "Dr. Ada Lovelace",
            syntheticProfileCode: "TEST-001",
            active: true,
            specialty: "Primary Care",
            experienceLevel: DoctorExperienceLevel.Experienced,
            yearsExperience: 14,
            dailyCapacity: 18,
            telehealthSupported: true,
            subspecialties: ["Preventive Care"],
            acceptedInsurances: ["Aetna"],
            languages: ["English", "Spanish"],
            visitTypes: ["Consult", "Telehealth"],
            scheduleTemplates:
            [
                new DoctorScheduleTemplate(DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(16, 0), 20, "Morning clinic")
            ],
            referralPatterns:
            [
                new ReferralPattern("Cardiology", "Escalates chest pain concerns.", 1)
            ],
            createdUtc: new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero),
            updatedUtc: new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero));

        Assert.Equal("Dr. Ada Lovelace", doctor.DisplayName);
        Assert.Equal("Primary Care", doctor.Specialty);
        Assert.True(doctor.TelehealthSupported);
        Assert.Equal(18, doctor.DailyCapacity);
        Assert.True(doctor.IsSynthetic);
        Assert.Single(doctor.ScheduleTemplates);
        Assert.Single(doctor.ReferralPatterns);
    }

    [Fact]
    public void Create_rejects_non_synthetic_doctors()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            SyntheticDoctor.Create(
                id: Guid.NewGuid(),
                displayName: "Dr. Ada Lovelace",
                syntheticProfileCode: "TEST-002",
                active: true,
                specialty: "Primary Care",
                experienceLevel: DoctorExperienceLevel.MidCareer,
                yearsExperience: 8,
                dailyCapacity: 12,
                telehealthSupported: true,
                subspecialties: ["Preventive Care"],
                acceptedInsurances: ["Aetna"],
                languages: ["English"],
                visitTypes: ["Consult"],
                scheduleTemplates:
                [
                    new DoctorScheduleTemplate(DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(16, 0), 20)
                ],
                referralPatterns:
                [
                    new ReferralPattern("Cardiology", "Escalates chest pain concerns.", 1)
                ],
                createdUtc: new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero),
                updatedUtc: new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero),
                isSynthetic: false));

        Assert.Contains("synthetic", exception.Message, StringComparison.OrdinalIgnoreCase);
    }
}
