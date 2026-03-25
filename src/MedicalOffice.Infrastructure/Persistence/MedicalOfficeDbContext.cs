using MedicalOffice.Domain.Doctors;
using Microsoft.EntityFrameworkCore;

namespace MedicalOffice.Infrastructure.Persistence;

public sealed class MedicalOfficeDbContext(DbContextOptions<MedicalOfficeDbContext> options)
    : DbContext(options)
{
    public DbSet<SyntheticDoctor> Doctors => Set<SyntheticDoctor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("clinic");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MedicalOfficeDbContext).Assembly);
    }
}
