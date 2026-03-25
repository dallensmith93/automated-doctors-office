namespace MedicalOffice.Application.Doctors;

public sealed record DoctorListResult
{
    public IReadOnlyList<DoctorListItemDto> Items { get; init; } = [];

    public int Page { get; init; }

    public int PageSize { get; init; }

    public int TotalCount { get; init; }
}
