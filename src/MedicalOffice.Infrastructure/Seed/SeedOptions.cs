namespace MedicalOffice.Infrastructure.Seed;

public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    public const string NoneMode = "none";
    public const string ReferenceMode = "reference";
    public const string DemoMode = "demo";

    public bool Enabled { get; set; }

    public string Mode { get; set; } = NoneMode;

    public bool IsKnownMode =>
        string.Equals(Mode, NoneMode, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(Mode, ReferenceMode, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(Mode, DemoMode, StringComparison.OrdinalIgnoreCase);
}
