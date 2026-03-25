using MedicalOffice.Domain.Doctors;

namespace MedicalOffice.Application.Doctors;

public sealed record DoctorDetailDto
{
    public Guid Id { get; init; }

    public string DisplayName { get; init; } = string.Empty;

    public string SyntheticProfileCode { get; init; } = string.Empty;

    public bool Active { get; init; }

    public string Specialty { get; init; } = string.Empty;

    public IReadOnlyList<string> Subspecialties { get; init; } = [];

    public IReadOnlyList<string> AcceptedInsurances { get; init; } = [];

    public bool TelehealthSupported { get; init; }

    public IReadOnlyList<string> Languages { get; init; } = [];

    public IReadOnlyList<string> VisitTypes { get; init; } = [];

    public DoctorExperienceLevel ExperienceLevel { get; init; }

    public int YearsExperience { get; init; }

    public int DailyCapacity { get; init; }

    public IReadOnlyList<DoctorScheduleTemplateDto> ScheduleTemplates { get; init; } = [];

    public IReadOnlyList<ReferralPatternDto> ReferralPatterns { get; init; } = [];

    public DateTimeOffset CreatedUtc { get; init; }

    public DateTimeOffset UpdatedUtc { get; init; }

    public bool IsSynthetic { get; init; }
}
