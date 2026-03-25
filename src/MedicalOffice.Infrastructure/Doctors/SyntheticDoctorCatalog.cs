using System.Security.Cryptography;
using System.Text;
using MedicalOffice.Domain.Doctors;

namespace MedicalOffice.Infrastructure.Doctors;

public static class SyntheticDoctorCatalog
{
    private static readonly DateTimeOffset ReferenceBaseUtc = new(2026, 1, 15, 8, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset GeneratedBaseUtc = new(2026, 2, 1, 8, 0, 0, TimeSpan.Zero);

    private static readonly IReadOnlyDictionary<string, string[]> SpecialtySubspecialties = new Dictionary<string, string[]>
    {
        ["Primary Care"] = ["Preventive Care", "Chronic Disease Management", "Women's Health"],
        ["Cardiology"] = ["Preventive Cardiology", "Arrhythmia Management", "Heart Failure"],
        ["Dermatology"] = ["Medical Dermatology", "Acne Care", "Dermatologic Procedures"],
        ["Endocrinology"] = ["Diabetes Management", "Thyroid Disorders", "Hormone Optimization"],
        ["Neurology"] = ["Headache Medicine", "Epilepsy", "Movement Disorders"],
        ["Orthopedics"] = ["Sports Medicine", "Joint Preservation", "Fracture Care"],
        ["Pediatrics"] = ["Well Child Care", "Immunizations", "Adolescent Care"],
        ["Psychiatry"] = ["Mood Disorders", "Anxiety Disorders", "ADHD"],
        ["Gastroenterology"] = ["Digestive Disorders", "Colorectal Screening", "Liver Care"],
        ["Oncology"] = ["Medical Oncology", "Survivorship Care", "Palliative Coordination"],
        ["Rheumatology"] = ["Autoimmune Disease", "Inflammatory Arthritis", "Infusion Support"],
        ["Urology"] = ["Kidney Stone Care", "Men's Health", "Urinary Incontinence"]
    };

    public static IReadOnlyList<SyntheticDoctor> CreateReferenceDoctors()
    {
        return
        [
            CreateDoctor(
                id: DeterministicGuid("reference-primary-care"),
                displayName: "Dr. Maya Alvarez",
                profileCode: "REF-PC-001",
                specialty: "Primary Care",
                active: true,
                experienceLevel: DoctorExperienceLevel.Experienced,
                yearsExperience: 12,
                dailyCapacity: 18,
                telehealthSupported: true,
                subspecialties: ["Preventive Care", "Women's Health"],
                acceptedInsurances: ["Aetna", "Blue Cross Blue Shield", "UnitedHealthcare"],
                languages: ["English", "Spanish"],
                visitTypes: ["Annual Wellness", "Acute Visit", "Telehealth"],
                scheduleTemplates: StandardSchedule(8, 20),
                referralPatterns: [Referral("Cardiology", "Coordinates follow-up for chest pain or abnormal ECG findings.", 1), Referral("Dermatology", "Routes unresolved skin concerns to specialty care.", 2)],
                createdOffsetMinutes: 0),
            CreateDoctor(
                id: DeterministicGuid("reference-cardiology"),
                displayName: "Dr. Daniel Kim",
                profileCode: "REF-CARD-002",
                specialty: "Cardiology",
                active: true,
                experienceLevel: DoctorExperienceLevel.Senior,
                yearsExperience: 18,
                dailyCapacity: 10,
                telehealthSupported: false,
                subspecialties: ["Preventive Cardiology", "Arrhythmia Management"],
                acceptedInsurances: ["Medicare", "Blue Cross Blue Shield", "UnitedHealthcare"],
                languages: ["English"],
                visitTypes: ["Consult", "Follow-Up"],
                scheduleTemplates: StandardSchedule(9, 15),
                referralPatterns: [Referral("Primary Care", "Receives referrals for general cardiovascular risk management.", 1), Referral("Emergency Medicine", "Escalates acute symptoms when needed.", 2)],
                createdOffsetMinutes: 10),
            CreateDoctor(
                id: DeterministicGuid("reference-dermatology"),
                displayName: "Dr. Leila Hassan",
                profileCode: "REF-DERM-003",
                specialty: "Dermatology",
                active: true,
                experienceLevel: DoctorExperienceLevel.Experienced,
                yearsExperience: 14,
                dailyCapacity: 14,
                telehealthSupported: true,
                subspecialties: ["Medical Dermatology", "Acne Care"],
                acceptedInsurances: ["Aetna", "Cigna", "Kaiser Permanente"],
                languages: ["English", "Arabic"],
                visitTypes: ["Consult", "Telehealth", "Procedure Review"],
                scheduleTemplates: StandardSchedule(8, 20),
                referralPatterns: [Referral("Primary Care", "Accepts common skin concerns from primary care.", 1), Referral("Oncology", "Coordinates suspicious lesion workups.", 2)],
                createdOffsetMinutes: 20),
            CreateDoctor(
                id: DeterministicGuid("reference-endocrinology"),
                displayName: "Dr. Priya Nair",
                profileCode: "REF-ENDO-004",
                specialty: "Endocrinology",
                active: true,
                experienceLevel: DoctorExperienceLevel.Experienced,
                yearsExperience: 15,
                dailyCapacity: 12,
                telehealthSupported: true,
                subspecialties: ["Diabetes Management", "Thyroid Disorders"],
                acceptedInsurances: ["Medicare", "UnitedHealthcare", "Humana"],
                languages: ["English", "Spanish"],
                visitTypes: ["Consult", "Telehealth", "Follow-Up"],
                scheduleTemplates: StandardSchedule(8, 20),
                referralPatterns: [Referral("Primary Care", "Receives chronic disease management referrals.", 1), Referral("Nutrition Services", "Coordinates diet and education follow-up.", 2)],
                createdOffsetMinutes: 30),
            CreateDoctor(
                id: DeterministicGuid("reference-neurology"),
                displayName: "Dr. Elise Fournier",
                profileCode: "REF-NEUR-005",
                specialty: "Neurology",
                active: true,
                experienceLevel: DoctorExperienceLevel.Senior,
                yearsExperience: 20,
                dailyCapacity: 8,
                telehealthSupported: false,
                subspecialties: ["Headache Medicine", "Epilepsy"],
                acceptedInsurances: ["Blue Cross Blue Shield", "Humana", "Medicare"],
                languages: ["English", "French"],
                visitTypes: ["Consult", "Follow-Up"],
                scheduleTemplates: StandardSchedule(9, 30),
                referralPatterns: [Referral("Primary Care", "Accepts complex neurologic symptom referrals.", 1), Referral("Emergency Medicine", "Prefers urgent evaluation for stroke-like symptoms.", 2)],
                createdOffsetMinutes: 40),
            CreateDoctor(
                id: DeterministicGuid("reference-orthopedics"),
                displayName: "Dr. Aaron Patel",
                profileCode: "REF-ORTHO-006",
                specialty: "Orthopedics",
                active: true,
                experienceLevel: DoctorExperienceLevel.Experienced,
                yearsExperience: 16,
                dailyCapacity: 16,
                telehealthSupported: false,
                subspecialties: ["Sports Medicine", "Joint Preservation"],
                acceptedInsurances: ["Aetna", "Blue Cross Blue Shield", "Workers Compensation"],
                languages: ["English"],
                visitTypes: ["Consult", "Procedure", "Follow-Up"],
                scheduleTemplates: StandardSchedule(7, 20),
                referralPatterns: [Referral("Physical Therapy", "Routes rehab-compatible cases after orthopedics review.", 1), Referral("Primary Care", "Accepts musculoskeletal referrals.", 2)],
                createdOffsetMinutes: 50),
            CreateDoctor(
                id: DeterministicGuid("reference-pediatrics"),
                displayName: "Dr. Sofia Moreno",
                profileCode: "REF-PEDS-007",
                specialty: "Pediatrics",
                active: true,
                experienceLevel: DoctorExperienceLevel.Experienced,
                yearsExperience: 11,
                dailyCapacity: 20,
                telehealthSupported: true,
                subspecialties: ["Well Child Care", "Immunizations"],
                acceptedInsurances: ["Medicaid", "Blue Cross Blue Shield", "Aetna"],
                languages: ["English", "Spanish"],
                visitTypes: ["Wellness", "Acute Visit", "Telehealth"],
                scheduleTemplates: StandardSchedule(8, 20),
                referralPatterns: [Referral("Primary Care", "Supports family referrals for routine pediatric care.", 1), Referral("Allergy & Immunology", "Routes persistent allergy concerns.", 2)],
                createdOffsetMinutes: 60),
            CreateDoctor(
                id: DeterministicGuid("reference-psychiatry"),
                displayName: "Dr. Jordan Brooks",
                profileCode: "REF-PSYCH-008",
                specialty: "Psychiatry",
                active: true,
                experienceLevel: DoctorExperienceLevel.Experienced,
                yearsExperience: 13,
                dailyCapacity: 11,
                telehealthSupported: true,
                subspecialties: ["Mood Disorders", "Anxiety Disorders"],
                acceptedInsurances: ["Aetna", "Cigna", "Optum"],
                languages: ["English", "Mandarin"],
                visitTypes: ["Consult", "Telehealth", "Follow-Up"],
                scheduleTemplates: StandardSchedule(9, 20),
                referralPatterns: [Referral("Primary Care", "Accepts behavioral health referrals.", 1), Referral("Social Work", "Coordinates support services when needed.", 2)],
                createdOffsetMinutes: 70),
            CreateDoctor(
                id: DeterministicGuid("reference-gastroenterology"),
                displayName: "Dr. Hannah Stein",
                profileCode: "REF-GI-009",
                specialty: "Gastroenterology",
                active: true,
                experienceLevel: DoctorExperienceLevel.Senior,
                yearsExperience: 19,
                dailyCapacity: 13,
                telehealthSupported: false,
                subspecialties: ["Digestive Disorders", "Colorectal Cancer Screening"],
                acceptedInsurances: ["UnitedHealthcare", "Medicare", "Cigna"],
                languages: ["English", "French"],
                visitTypes: ["Consult", "Procedure Review", "Follow-Up"],
                scheduleTemplates: StandardSchedule(8, 20),
                referralPatterns: [Referral("Primary Care", "Accepts GI symptom referrals and preventive screening follow-up.", 1), Referral("Surgery", "Coordinates procedural escalation.", 2)],
                createdOffsetMinutes: 80),
            CreateDoctor(
                id: DeterministicGuid("reference-oncology"),
                displayName: "Dr. Olivia Chen",
                profileCode: "REF-ONC-010",
                specialty: "Oncology",
                active: true,
                experienceLevel: DoctorExperienceLevel.Senior,
                yearsExperience: 21,
                dailyCapacity: 9,
                telehealthSupported: true,
                subspecialties: ["Medical Oncology", "Survivorship Care"],
                acceptedInsurances: ["Cigna", "Blue Cross Blue Shield", "Medicare"],
                languages: ["English", "Spanish"],
                visitTypes: ["Consult", "Telehealth", "Follow-Up"],
                scheduleTemplates: StandardSchedule(8, 20),
                referralPatterns: [Referral("Primary Care", "Coordinates cancer-related referrals and follow-up.", 1), Referral("Radiology", "Coordinates imaging review.", 2)],
                createdOffsetMinutes: 90),
            CreateDoctor(
                id: DeterministicGuid("reference-rheumatology"),
                displayName: "Dr. Samuel Okafor",
                profileCode: "REF-RHEUM-011",
                specialty: "Rheumatology",
                active: true,
                experienceLevel: DoctorExperienceLevel.Experienced,
                yearsExperience: 17,
                dailyCapacity: 10,
                telehealthSupported: true,
                subspecialties: ["Autoimmune Disease", "Inflammatory Arthritis"],
                acceptedInsurances: ["Aetna", "Medicare", "Kaiser Permanente"],
                languages: ["English", "Portuguese"],
                visitTypes: ["Consult", "Telehealth", "Follow-Up"],
                scheduleTemplates: StandardSchedule(8, 20),
                referralPatterns: [Referral("Primary Care", "Takes chronic inflammatory disease referrals.", 1), Referral("Physical Therapy", "Coordinates mobility-focused follow-up.", 2)],
                createdOffsetMinutes: 100),
            CreateDoctor(
                id: DeterministicGuid("reference-urology"),
                displayName: "Dr. Isabella Rossi",
                profileCode: "REF-URO-012",
                specialty: "Urology",
                active: true,
                experienceLevel: DoctorExperienceLevel.Experienced,
                yearsExperience: 15,
                dailyCapacity: 15,
                telehealthSupported: false,
                subspecialties: ["Kidney Stone Care", "Men's Health"],
                acceptedInsurances: ["UnitedHealthcare", "Blue Cross Blue Shield", "Aetna"],
                languages: ["English", "Hindi"],
                visitTypes: ["Consult", "Procedure", "Follow-Up"],
                scheduleTemplates: StandardSchedule(7, 20),
                referralPatterns: [Referral("Primary Care", "Accepts urinary and prostate care referrals.", 1), Referral("Oncology", "Coordinates suspicious urologic workups.", 2)],
                createdOffsetMinutes: 110)
        ];
    }

    public static IReadOnlyList<SyntheticDoctor> Generate(int seed, int count)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Count must be positive.");
        }

        var random = new Random(seed);
        var specialties = SpecialtySubspecialties.Keys.ToArray();
        string[] firstNames = ["Avery", "Maya", "Noah", "Priya", "Leila", "Sofia", "Jordan", "Samuel", "Olivia", "Elise", "Daniel", "Isabella"];
        string[] lastNames = ["Nguyen", "Patel", "Brooks", "Kim", "Rossi", "Stein", "Moreno", "Hassan", "Alvarez", "Okafor", "Fournier", "Chen"];
        string[] insurancePlans = ["Aetna", "Blue Cross Blue Shield", "Cigna", "Humana", "Kaiser Permanente", "Medicaid", "Medicare", "Optum", "UnitedHealthcare"];
        string[] languagePool = ["English", "Spanish", "French", "Arabic", "Mandarin", "Portuguese", "Hindi"];
        string[] visitTypes = ["Consult", "Follow-Up", "Telehealth", "Wellness", "Procedure Review", "Acute Visit"];

        var doctors = new List<SyntheticDoctor>(count);

        for (var index = 0; index < count; index++)
        {
            var specialty = specialties[(index + random.Next(specialties.Length)) % specialties.Length];
            var displayName = $"Dr. {firstNames[(seed + index) % firstNames.Length]} {lastNames[(seed * 3 + index) % lastNames.Length]}";
            var profileCode = $"GEN-{seed:D8}-{index + 1:D3}";
            var telehealthSupported = ((seed + index) % 3) != 0;
            var active = (index % 5) != 4;
            var yearsExperience = 4 + ((seed + index * 3) % 17);
            var experienceLevel = yearsExperience switch
            {
                <= 4 => DoctorExperienceLevel.Resident,
                <= 7 => DoctorExperienceLevel.EarlyCareer,
                <= 12 => DoctorExperienceLevel.MidCareer,
                <= 17 => DoctorExperienceLevel.Experienced,
                _ => DoctorExperienceLevel.Senior
            };
            var dailyCapacity = 8 + ((seed + index * 2) % 14);
            var createdUtc = GeneratedBaseUtc.AddDays(index).AddMinutes(seed % 240);
            var updatedUtc = createdUtc.AddMinutes(15);

            doctors.Add(CreateDoctor(
                id: DeterministicGuid($"{seed}:{index}"),
                displayName: displayName,
                profileCode: profileCode,
                specialty: specialty,
                active: active,
                experienceLevel: experienceLevel,
                yearsExperience: yearsExperience,
                dailyCapacity: dailyCapacity,
                telehealthSupported: telehealthSupported,
                subspecialties: PickDistinct(random, SpecialtySubspecialties[specialty], 2),
                acceptedInsurances: PickDistinct(random, insurancePlans, 3),
                languages: PickDistinct(random, languagePool, telehealthSupported ? 2 : 1),
                visitTypes: PickDistinct(random, visitTypes, telehealthSupported ? 3 : 2),
                scheduleTemplates: StandardSchedule(8 + (index % 2), telehealthSupported ? 20 : 15),
                referralPatterns: CreateReferralPatterns(specialty),
                createdUtc: createdUtc,
                updatedUtc: updatedUtc));
        }

        return doctors;
    }

    private static SyntheticDoctor CreateDoctor(
        Guid id,
        string displayName,
        string profileCode,
        string specialty,
        bool active,
        DoctorExperienceLevel experienceLevel,
        int yearsExperience,
        int dailyCapacity,
        bool telehealthSupported,
        IReadOnlyCollection<string> subspecialties,
        IReadOnlyCollection<string> acceptedInsurances,
        IReadOnlyCollection<string> languages,
        IReadOnlyCollection<string> visitTypes,
        IReadOnlyCollection<DoctorScheduleTemplate> scheduleTemplates,
        IReadOnlyCollection<ReferralPattern> referralPatterns,
        DateTimeOffset createdUtc = default,
        DateTimeOffset updatedUtc = default,
        int createdOffsetMinutes = 0)
    {
        if (createdUtc == default)
        {
            createdUtc = ReferenceBaseUtc.AddMinutes(createdOffsetMinutes);
        }

        if (updatedUtc == default)
        {
            updatedUtc = createdUtc;
        }

        return SyntheticDoctor.Create(
            id: id,
            displayName: displayName,
            syntheticProfileCode: profileCode,
            active: active,
            specialty: specialty,
            experienceLevel: experienceLevel,
            yearsExperience: yearsExperience,
            dailyCapacity: dailyCapacity,
            telehealthSupported: telehealthSupported,
            subspecialties: subspecialties,
            acceptedInsurances: acceptedInsurances,
            languages: languages,
            visitTypes: visitTypes,
            scheduleTemplates: scheduleTemplates,
            referralPatterns: referralPatterns,
            createdUtc: createdUtc,
            updatedUtc: updatedUtc,
            isSynthetic: true);
    }

    private static IReadOnlyList<DoctorScheduleTemplate> StandardSchedule(int startHour, int slotLengthMinutes)
    {
        return
        [
            new DoctorScheduleTemplate(DayOfWeek.Monday, TimeOnly.FromTimeSpan(TimeSpan.FromHours(startHour)), TimeOnly.FromTimeSpan(TimeSpan.FromHours(startHour + 8)), slotLengthMinutes, "Morning clinic"),
            new DoctorScheduleTemplate(DayOfWeek.Wednesday, TimeOnly.FromTimeSpan(TimeSpan.FromHours(startHour)), TimeOnly.FromTimeSpan(TimeSpan.FromHours(startHour + 8)), slotLengthMinutes, "Midweek clinic"),
            new DoctorScheduleTemplate(DayOfWeek.Friday, TimeOnly.FromTimeSpan(TimeSpan.FromHours(startHour)), TimeOnly.FromTimeSpan(TimeSpan.FromHours(startHour + 8)), slotLengthMinutes, "Afternoon follow-up block")
        ];
    }

    private static IReadOnlyList<ReferralPattern> CreateReferralPatterns(string specialty)
    {
        return specialty switch
        {
            "Primary Care" => new[] { Referral("Cardiology", "Coordinates follow-up for chest pain or abnormal ECG findings.", 1), Referral("Dermatology", "Routes unresolved skin concerns to specialty care.", 2) },
            "Cardiology" => new[] { Referral("Primary Care", "Receives referrals for general cardiovascular risk management.", 1), Referral("Emergency Medicine", "Escalates acute symptoms when needed.", 2) },
            "Dermatology" => new[] { Referral("Primary Care", "Accepts common skin concerns from primary care.", 1), Referral("Oncology", "Coordinates suspicious lesion workups.", 2) },
            "Endocrinology" => new[] { Referral("Primary Care", "Receives chronic disease management referrals.", 1), Referral("Nutrition Services", "Coordinates diet and education follow-up.", 2) },
            "Neurology" => new[] { Referral("Primary Care", "Accepts complex neurologic symptom referrals.", 1), Referral("Emergency Medicine", "Prefers urgent evaluation for stroke-like symptoms.", 2) },
            "Orthopedics" => new[] { Referral("Physical Therapy", "Routes rehab-compatible cases after orthopedics review.", 1), Referral("Primary Care", "Accepts musculoskeletal referrals.", 2) },
            "Pediatrics" => new[] { Referral("Primary Care", "Supports family referrals for routine pediatric care.", 1), Referral("Allergy & Immunology", "Routes persistent allergy concerns.", 2) },
            "Psychiatry" => new[] { Referral("Primary Care", "Accepts behavioral health referrals.", 1), Referral("Social Work", "Coordinates support services when needed.", 2) },
            "Gastroenterology" => new[] { Referral("Primary Care", "Accepts GI symptom referrals and preventive screening follow-up.", 1), Referral("Surgery", "Coordinates procedural escalation.", 2) },
            "Oncology" => new[] { Referral("Primary Care", "Coordinates cancer-related referrals and follow-up.", 1), Referral("Radiology", "Coordinates imaging review.", 2) },
            "Rheumatology" => new[] { Referral("Primary Care", "Takes chronic inflammatory disease referrals.", 1), Referral("Physical Therapy", "Coordinates mobility-focused follow-up.", 2) },
            "Urology" => new[] { Referral("Primary Care", "Accepts urinary and prostate care referrals.", 1), Referral("Oncology", "Coordinates suspicious urologic workups.", 2) },
            _ => new[] { Referral("Primary Care", "General referral pattern.", 1) }
        };
    }

    private static ReferralPattern Referral(string specialty, string rationale, int priority) =>
        new(specialty, rationale, priority);

    private static IReadOnlyList<string> PickDistinct(Random random, IReadOnlyList<string> source, int count)
    {
        var pool = source.ToArray();
        var picks = new List<string>(count);

        while (picks.Count < count && pool.Length > 0)
        {
            var index = random.Next(pool.Length);
            picks.Add(pool[index]);
            pool = pool.Where((_, currentIndex) => currentIndex != index).ToArray();
        }

        return picks;
    }

    private static Guid DeterministicGuid(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        var guidBytes = new byte[16];
        Array.Copy(bytes, guidBytes, guidBytes.Length);
        return new Guid(guidBytes);
    }
}
