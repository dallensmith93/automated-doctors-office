using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MedicalOffice.Infrastructure.Seed;

public sealed class SeedRunner(IOptions<SeedOptions> options)
{
    private readonly SeedOptions _options = options.Value;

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
            SeedOptions.ReferenceMode => Task.CompletedTask,
            SeedOptions.DemoMode => Task.CompletedTask,
            _ => Task.CompletedTask
        };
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
