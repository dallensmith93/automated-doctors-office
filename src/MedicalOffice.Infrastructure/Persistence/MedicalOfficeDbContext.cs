using Microsoft.EntityFrameworkCore;

namespace MedicalOffice.Infrastructure.Persistence;

public sealed class MedicalOfficeDbContext(DbContextOptions<MedicalOfficeDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("clinic");
    }
}
