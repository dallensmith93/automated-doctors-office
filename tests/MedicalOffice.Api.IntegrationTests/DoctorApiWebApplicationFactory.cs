using MedicalOffice.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MedicalOffice.Api.IntegrationTests;

public sealed class DoctorApiWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"doctor-api-tests-{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<MedicalOfficeDbContext>>();
            services.RemoveAll<MedicalOfficeDbContext>();

            services.AddDbContext<MedicalOfficeDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));
        });
    }
}
