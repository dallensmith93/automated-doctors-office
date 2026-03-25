using MedicalOffice.Domain.Doctors;
using MedicalOffice.Infrastructure.Doctors;
using MedicalOffice.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MedicalOffice.Infrastructure.Seed;

public sealed class SeedRunner(
    IOptions<SeedOptions> options,
    MedicalOfficeDbContext dbContext,
    SyntheticDoctorGenerator doctorGenerator)
{
    private readonly SeedOptions _options = options.Value;
    private readonly MedicalOfficeDbContext _dbContext = dbContext;
    private readonly SyntheticDoctorGenerator _doctorGenerator = doctorGenerator;

    public Task RunAsync(ILogger logger, string environmentName, CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
        {
            logger.LogInformation("Seed runner skipped because seeding is disabled.");
            return Task.CompletedTask;
        }

        if (!_options.IsKnownMode)
        {
            throw new InvalidOperationException($"Unsupported seed mode '{_options.Mode}'.");
        }

        var normalizedMode = _options.Mode.ToLowerInvariant();
        logger.LogInformation(
            "Seed runner executing deterministic synthetic seed setup in {Mode} mode for {Environment}.",
            normalizedMode,
            environmentName);

        return normalizedMode switch
        {
            SeedOptions.NoneMode => Task.CompletedTask,
            SeedOptions.ReferenceMode => RunDoctorSeedAsync(logger, "reference", _doctorGenerator.CreateReferenceDoctors(), cancellationToken),
            SeedOptions.DemoMode => RunDoctorSeedAsync(logger, "demo", _doctorGenerator.Generate(20260201, 20), cancellationToken),
            _ => Task.CompletedTask
        };
    }

    private async Task RunDoctorSeedAsync(
        ILogger logger,
        string mode,
        IReadOnlyList<SyntheticDoctor> doctors,
        CancellationToken cancellationToken)
    {
        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);

        if (await _dbContext.Doctors.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Seed runner skipped doctor inserts because records already exist.");
            return;
        }

        await _dbContext.Doctors.AddRangeAsync(doctors, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seed runner inserted {Count} synthetic doctors in {Mode} mode.", doctors.Count, mode);
    }
}

public static class SeedRunnerServiceCollectionExtensions
{
    public static async Task RunSeedAsync(
        this IServiceProvider services,
        ILogger logger,
        string environmentName,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var runner = scope.ServiceProvider.GetRequiredService<SeedRunner>();
        await runner.RunAsync(logger, environmentName, cancellationToken);
    }
}
