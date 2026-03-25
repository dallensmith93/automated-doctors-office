namespace MedicalOffice.Application.Doctors;

public sealed record ReferralPatternDto
{
    public string Specialty { get; init; } = string.Empty;

    public string Rationale { get; init; } = string.Empty;

    public int Priority { get; init; }
}
