using MedicalOffice.Domain.Doctors;

namespace MedicalOffice.Infrastructure.Doctors;

public sealed class SyntheticDoctorGenerator
{
    public IReadOnlyList<SyntheticDoctor> CreateReferenceDoctors()
    {
        return SyntheticDoctorCatalog.CreateReferenceDoctors();
    }

    public IReadOnlyList<SyntheticDoctor> Generate(int seed, int count)
    {
        return SyntheticDoctorCatalog.Generate(seed, count);
    }
}
