namespace MedicalOffice.Application.Doctors;

public sealed class DoctorGenerationRequest
{
    public int Seed { get; set; } = 20260201;

    public int Count { get; set; } = 12;
}
