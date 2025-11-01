namespace RevaliNow.Server.DTO;

public class ExercisePerDayViewDTO
{
    public int ExercisePlanId { get; set; }
    public required string PatientId { get; set; }
    public int ExerciseId { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string VideoUrl { get; set; }
    public required string RevalidationDoctorId { get; set; }
    public DateTime Date { get; set; }
    public uint Repetitions { get; set; }
    public uint Sets { get; set; }
    public uint FrequencyPerDay { get; set; }
    public string? Notes { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public uint FrequencyCompletedCount { get; set; }
    public bool IsCompleted { get; set; }
}