namespace RevaliNow.Server.DTO;

public class NoteDTO
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public required string Content { get; set; }
}