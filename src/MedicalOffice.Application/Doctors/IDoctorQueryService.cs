namespace MedicalOffice.Application.Doctors;

public interface IDoctorQueryService
{
    Task<DoctorListResult> GetDoctorsAsync(DoctorListQuery query, CancellationToken cancellationToken = default);

    Task<DoctorDetailDto?> GetDoctorAsync(Guid id, CancellationToken cancellationToken = default);
}
