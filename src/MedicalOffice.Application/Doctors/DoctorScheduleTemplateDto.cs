namespace MedicalOffice.Application.Doctors;

public sealed record DoctorScheduleTemplateDto
{
    public DayOfWeek DayOfWeek { get; init; }

    public TimeOnly StartTime { get; init; }

    public TimeOnly EndTime { get; init; }

    public int SlotLengthMinutes { get; init; }

    public string? Note { get; init; }
}
