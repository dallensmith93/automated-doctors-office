namespace MedicalOffice.Domain.Doctors;

public sealed class ReferralPattern
{
    private ReferralPattern()
    {
    }

    public ReferralPattern(string specialty, string rationale, int priority)
    {
        Specialty = Normalize(specialty, nameof(specialty));
        Rationale = Normalize(rationale, nameof(rationale));

        if (priority < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(priority), "Priority must be non-negative.");
        }

        Priority = priority;
    }

    public string Specialty { get; private set; } = string.Empty;

    public string Rationale { get; private set; } = string.Empty;

    public int Priority { get; private set; }

    private static string Normalize(string value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", paramName);
        }

        return value.Trim();
    }
}
