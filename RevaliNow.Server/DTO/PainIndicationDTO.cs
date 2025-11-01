namespace RevaliNow.Server.DTO;

public class PainIndicationDTO
{
    public int Id { get; set; }
    public required string PatientId { get; set; }
    public DateTime CreatedAt { get; set; }
    public int PainLevel { get; set; }
    public required string Explanation { get; set; }
}