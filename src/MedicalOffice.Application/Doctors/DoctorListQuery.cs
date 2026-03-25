namespace MedicalOffice.Application.Doctors;

public sealed class DoctorListQuery
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    public string? Specialty { get; set; }

    public string? Language { get; set; }

    public string? Insurance { get; set; }

    public bool? TelehealthSupported { get; set; }

    public bool? Active { get; set; }

    public bool SyntheticOnly { get; set; } = true;
}
