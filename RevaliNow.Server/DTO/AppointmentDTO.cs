namespace RevaliNow.Server.DTO;

public class AppointmentDTO
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public uint DurationInMinutes { get; set; }
    public string AppointmentType { get; set; }
    public string PatientId { get; set; }
    public string RevalidationDoctorId { get; set; }
    public string Status { get; set; }
}