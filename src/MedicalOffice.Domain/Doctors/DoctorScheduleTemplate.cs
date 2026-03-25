namespace MedicalOffice.Domain.Doctors;

public sealed class DoctorScheduleTemplate
{
    private DoctorScheduleTemplate()
    {
    }

    public DoctorScheduleTemplate(
        DayOfWeek dayOfWeek,
        TimeOnly startTime,
        TimeOnly endTime,
        int slotLengthMinutes,
        string? note = null)
    {
        if (endTime <= startTime)
        {
            throw new ArgumentException("End time must be after start time.", nameof(endTime));
        }

        if (slotLengthMinutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(slotLengthMinutes), "Slot length must be positive.");
        }

        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        SlotLengthMinutes = slotLengthMinutes;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
    }

    public DayOfWeek DayOfWeek { get; private set; }

    public TimeOnly StartTime { get; private set; }

    public TimeOnly EndTime { get; private set; }

    public int SlotLengthMinutes { get; private set; }

    public string? Note { get; private set; }
}
