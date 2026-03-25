namespace MedicalOffice.Domain.Doctors;

public sealed class DoctorStringValue
{
    private DoctorStringValue()
    {
    }

    public DoctorStringValue(string value)
    {
        Value = Normalize(value);
    }

    public string Value { get; private set; } = string.Empty;

    private static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", nameof(value));
        }

        return value.Trim();
    }
}
