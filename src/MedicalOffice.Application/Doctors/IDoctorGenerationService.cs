namespace MedicalOffice.Application.Doctors;

public interface IDoctorGenerationService
{
    Task<DoctorGenerationResult> GenerateAsync(DoctorGenerationRequest request, CancellationToken cancellationToken = default);
}
