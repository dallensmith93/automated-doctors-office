namespace MedicalOffice.Application.Doctors;

public sealed record DoctorGenerationResult
{
    public int Seed { get; init; }

    public int RequestedCount { get; init; }

    public IReadOnlyList<DoctorDetailDto> Doctors { get; init; } = [];
}
