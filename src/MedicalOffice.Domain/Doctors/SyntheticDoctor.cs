namespace MedicalOffice.Domain.Doctors;

public sealed class SyntheticDoctor
{
    private readonly List<DoctorStringValue> _subspecialties = [];
    private readonly List<DoctorStringValue> _acceptedInsurances = [];
    private readonly List<DoctorStringValue> _languages = [];
    private readonly List<DoctorStringValue> _visitTypes = [];
    private readonly List<DoctorScheduleTemplate> _scheduleTemplates = [];
    private readonly List<ReferralPattern> _referralPatterns = [];

    private SyntheticDoctor()
    {
    }

    private SyntheticDoctor(
        Guid id,
        string displayName,
        string syntheticProfileCode,
        bool active,
        string specialty,
        DoctorExperienceLevel experienceLevel,
        int yearsExperience,
        int dailyCapacity,
        bool telehealthSupported,
        IEnumerable<string> subspecialties,
        IEnumerable<string> acceptedInsurances,
        IEnumerable<string> languages,
        IEnumerable<string> visitTypes,
        IEnumerable<DoctorScheduleTemplate> scheduleTemplates,
        IEnumerable<ReferralPattern> referralPatterns,
        DateTimeOffset createdUtc,
        DateTimeOffset updatedUtc,
        bool isSynthetic)
    {
        if (!isSynthetic)
        {
            throw new ArgumentException("Synthetic doctors must be marked synthetic.", nameof(isSynthetic));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Display name is required.", nameof(displayName));
        }

        if (string.IsNullOrWhiteSpace(syntheticProfileCode))
        {
            throw new ArgumentException("Synthetic profile code is required.", nameof(syntheticProfileCode));
        }

        if (string.IsNullOrWhiteSpace(specialty))
        {
            throw new ArgumentException("Specialty is required.", nameof(specialty));
        }

        if (yearsExperience < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(yearsExperience), "Years of experience must be non-negative.");
        }

        if (dailyCapacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dailyCapacity), "Daily capacity must be positive.");
        }

        if (createdUtc > updatedUtc)
        {
            throw new ArgumentException("Created time cannot be after updated time.", nameof(updatedUtc));
        }

        Id = id;
        DisplayName = displayName.Trim();
        SyntheticProfileCode = syntheticProfileCode.Trim();
        Active = active;
        Specialty = specialty.Trim();
        ExperienceLevel = experienceLevel;
        YearsExperience = yearsExperience;
        DailyCapacity = dailyCapacity;
        TelehealthSupported = telehealthSupported;
        CreatedUtc = createdUtc;
        UpdatedUtc = updatedUtc;
        IsSynthetic = true;

        _subspecialties.AddRange(NormalizeValues(subspecialties));
        _acceptedInsurances.AddRange(NormalizeValues(acceptedInsurances));
        _languages.AddRange(NormalizeValues(languages));
        _visitTypes.AddRange(NormalizeValues(visitTypes));
        _scheduleTemplates.AddRange(scheduleTemplates);
        _referralPatterns.AddRange(referralPatterns);
    }

    public Guid Id { get; private set; }

    public string DisplayName { get; private set; } = string.Empty;

    public string SyntheticProfileCode { get; private set; } = string.Empty;

    public bool Active { get; private set; }

    public string Specialty { get; private set; } = string.Empty;

    public List<DoctorStringValue> Subspecialties => _subspecialties;

    public List<DoctorStringValue> AcceptedInsurances => _acceptedInsurances;

    public bool TelehealthSupported { get; private set; }

    public List<DoctorStringValue> Languages => _languages;

    public List<DoctorStringValue> VisitTypes => _visitTypes;

    public DoctorExperienceLevel ExperienceLevel { get; private set; }

    public int YearsExperience { get; private set; }

    public int DailyCapacity { get; private set; }

    public List<DoctorScheduleTemplate> ScheduleTemplates => _scheduleTemplates;

    public List<ReferralPattern> ReferralPatterns => _referralPatterns;

    public DateTimeOffset CreatedUtc { get; private set; }

    public DateTimeOffset UpdatedUtc { get; private set; }

    public bool IsSynthetic { get; private set; }

    public static SyntheticDoctor Create(
        Guid id,
        string displayName,
        string syntheticProfileCode,
        bool active,
        string specialty,
        DoctorExperienceLevel experienceLevel,
        int yearsExperience,
        int dailyCapacity,
        bool telehealthSupported,
        IEnumerable<string> subspecialties,
        IEnumerable<string> acceptedInsurances,
        IEnumerable<string> languages,
        IEnumerable<string> visitTypes,
        IEnumerable<DoctorScheduleTemplate> scheduleTemplates,
        IEnumerable<ReferralPattern> referralPatterns,
        DateTimeOffset createdUtc,
        DateTimeOffset updatedUtc,
        bool isSynthetic = true)
    {
        return new SyntheticDoctor(
            id,
            displayName,
            syntheticProfileCode,
            active,
            specialty,
            experienceLevel,
            yearsExperience,
            dailyCapacity,
            telehealthSupported,
            subspecialties,
            acceptedInsurances,
            languages,
            visitTypes,
            scheduleTemplates,
            referralPatterns,
            createdUtc,
            updatedUtc,
            isSynthetic);
    }

    private static IEnumerable<DoctorStringValue> NormalizeValues(IEnumerable<string> values)
    {
        foreach (var value in values)
        {
            yield return new DoctorStringValue(value);
        }
    }
}
