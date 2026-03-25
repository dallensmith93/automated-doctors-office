using MedicalOffice.Domain.Doctors;
using MedicalOffice.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedicalOffice.Infrastructure.Doctors;

public interface IDoctorRepository
{
    Task<List<SyntheticDoctor>> ListAsync(CancellationToken cancellationToken = default);

    Task<SyntheticDoctor?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<SyntheticDoctor?> FindByProfileCodeAsync(string profileCode, CancellationToken cancellationToken = default);

    Task AddRangeAsync(IEnumerable<SyntheticDoctor> doctors, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(CancellationToken cancellationToken = default);
}

public sealed class DoctorRepository(MedicalOfficeDbContext dbContext) : IDoctorRepository
{
    public Task<List<SyntheticDoctor>> ListAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.Doctors
            .AsNoTracking()
            .OrderBy(doctor => doctor.DisplayName)
            .ToListAsync(cancellationToken);
    }

    public Task<SyntheticDoctor?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.Doctors
            .AsNoTracking()
            .FirstOrDefaultAsync(doctor => doctor.Id == id, cancellationToken);
    }

    public Task<SyntheticDoctor?> FindByProfileCodeAsync(string profileCode, CancellationToken cancellationToken = default)
    {
        return dbContext.Doctors
            .AsNoTracking()
            .FirstOrDefaultAsync(doctor => doctor.SyntheticProfileCode == profileCode, cancellationToken);
    }

    public Task AddRangeAsync(IEnumerable<SyntheticDoctor> doctors, CancellationToken cancellationToken = default)
    {
        return dbContext.Doctors.AddRangeAsync(doctors, cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> AnyAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.Doctors.AnyAsync(cancellationToken);
    }
}
