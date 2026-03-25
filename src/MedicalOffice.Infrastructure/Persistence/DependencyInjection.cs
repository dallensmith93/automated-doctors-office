using MedicalOffice.Application.Doctors;
using MedicalOffice.Infrastructure.Doctors;
using MedicalOffice.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MedicalOffice.Infrastructure.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Connection string 'Postgres' is required.");

        services.AddDbContext<MedicalOfficeDbContext>(options =>
        {
            if (connectionString.StartsWith("InMemory", StringComparison.OrdinalIgnoreCase))
            {
                var databaseName = "MedicalOffice";
                var separatorIndex = connectionString.IndexOf(':');
                if (separatorIndex >= 0 && separatorIndex < connectionString.Length - 1)
                {
                    databaseName = connectionString[(separatorIndex + 1)..];
                }

                options.UseInMemoryDatabase(databaseName);
            }
            else
            {
                options.UseNpgsql(connectionString, npgsql =>
                {
                    npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "clinic");
                });
            }
        });

        services.AddSingleton<SyntheticDoctorGenerator>();
        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<DoctorService>();
        services.AddScoped<IDoctorQueryService>(sp => sp.GetRequiredService<DoctorService>());
        services.AddScoped<IDoctorGenerationService>(sp => sp.GetRequiredService<DoctorService>());
        services.Configure<SeedOptions>(configuration.GetSection(SeedOptions.SectionName));
        services.AddScoped<SeedRunner>();

        return services;
    }
}
