using MedicalOffice.Application.Doctors;
using MedicalOffice.Domain.Doctors;

namespace MedicalOffice.Infrastructure.Doctors;

public sealed class DoctorService(IDoctorRepository repository, SyntheticDoctorGenerator generator)
    : IDoctorQueryService, IDoctorGenerationService
{
    private const int MaxPageSize = 100;

    public async Task<DoctorListResult> GetDoctorsAsync(DoctorListQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var doctors = await repository.ListAsync(cancellationToken);
        var filtered = doctors.AsEnumerable();

        if (query.SyntheticOnly)
        {
            filtered = filtered.Where(doctor => doctor.IsSynthetic);
        }

        if (query.Active.HasValue)
        {
            filtered = filtered.Where(doctor => doctor.Active == query.Active.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Specialty))
        {
            filtered = filtered.Where(doctor =>
                string.Equals(doctor.Specialty, query.Specialty, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(query.Language))
        {
            filtered = filtered.Where(doctor => doctor.Languages.Any(language =>
                string.Equals(language.Value, query.Language, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(query.Insurance))
        {
            filtered = filtered.Where(doctor => doctor.AcceptedInsurances.Any(insurance =>
                string.Equals(insurance.Value, query.Insurance, StringComparison.OrdinalIgnoreCase)));
        }

        if (query.TelehealthSupported.HasValue)
        {
            filtered = filtered.Where(doctor => doctor.TelehealthSupported == query.TelehealthSupported.Value);
        }

        var totalCount = filtered.Count();
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);
        var items = filtered
            .OrderBy(doctor => doctor.DisplayName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapListItem)
            .ToList();

        return new DoctorListResult
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<DoctorDetailDto?> GetDoctorAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var doctor = await repository.FindByIdAsync(id, cancellationToken);
        return doctor is null ? null : MapDetail(doctor);
    }

    public async Task<DoctorGenerationResult> GenerateAsync(DoctorGenerationRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request.Count), "Count must be positive.");
        }

        var generated = generator.Generate(request.Seed, request.Count);
        var doctorsToInsert = new List<SyntheticDoctor>();
        var resultDoctors = new List<SyntheticDoctor>(generated.Count);

        foreach (var doctor in generated)
        {
            var existing = await repository.FindByProfileCodeAsync(doctor.SyntheticProfileCode, cancellationToken);
            if (existing is not null)
            {
                resultDoctors.Add(existing);
                continue;
            }

            doctorsToInsert.Add(doctor);
            resultDoctors.Add(doctor);
        }

        if (doctorsToInsert.Count > 0)
        {
            await repository.AddRangeAsync(doctorsToInsert, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
        }

        return new DoctorGenerationResult
        {
            Seed = request.Seed,
            RequestedCount = request.Count,
            Doctors = resultDoctors.Select(MapDetail).ToArray()
        };
    }

    private static DoctorListItemDto MapListItem(SyntheticDoctor doctor)
    {
        return new DoctorListItemDto
        {
            Id = doctor.Id,
            DisplayName = doctor.DisplayName,
            SyntheticProfileCode = doctor.SyntheticProfileCode,
            Active = doctor.Active,
            Specialty = doctor.Specialty,
            Subspecialties = doctor.Subspecialties.Select(item => item.Value).ToArray(),
            AcceptedInsurances = doctor.AcceptedInsurances.Select(item => item.Value).ToArray(),
            TelehealthSupported = doctor.TelehealthSupported,
            Languages = doctor.Languages.Select(item => item.Value).ToArray(),
            VisitTypes = doctor.VisitTypes.Select(item => item.Value).ToArray(),
            ExperienceLevel = doctor.ExperienceLevel,
            YearsExperience = doctor.YearsExperience,
            DailyCapacity = doctor.DailyCapacity,
            IsSynthetic = doctor.IsSynthetic
        };
    }

    private static DoctorDetailDto MapDetail(SyntheticDoctor doctor)
    {
        return new DoctorDetailDto
        {
            Id = doctor.Id,
            DisplayName = doctor.DisplayName,
            SyntheticProfileCode = doctor.SyntheticProfileCode,
            Active = doctor.Active,
            Specialty = doctor.Specialty,
            Subspecialties = doctor.Subspecialties.Select(item => item.Value).ToArray(),
            AcceptedInsurances = doctor.AcceptedInsurances.Select(item => item.Value).ToArray(),
            TelehealthSupported = doctor.TelehealthSupported,
            Languages = doctor.Languages.Select(item => item.Value).ToArray(),
            VisitTypes = doctor.VisitTypes.Select(item => item.Value).ToArray(),
            ExperienceLevel = doctor.ExperienceLevel,
            YearsExperience = doctor.YearsExperience,
            DailyCapacity = doctor.DailyCapacity,
            ScheduleTemplates = doctor.ScheduleTemplates.Select(template => new DoctorScheduleTemplateDto
            {
                DayOfWeek = template.DayOfWeek,
                StartTime = template.StartTime,
                EndTime = template.EndTime,
                SlotLengthMinutes = template.SlotLengthMinutes,
                Note = template.Note
            }).ToArray(),
            ReferralPatterns = doctor.ReferralPatterns.Select(pattern => new ReferralPatternDto
            {
                Specialty = pattern.Specialty,
                Rationale = pattern.Rationale,
                Priority = pattern.Priority
            }).ToArray(),
            CreatedUtc = doctor.CreatedUtc,
            UpdatedUtc = doctor.UpdatedUtc,
            IsSynthetic = doctor.IsSynthetic
        };
    }
}
