using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RevaliNow.Server.Models;

public class Note
{
    public int Id { get; set; }
    public string PatientId { get; set; }
    public ApplicationUser? Patient { get; set; }
    public DateTime CreatedAt { get; set; }
    [StringLength(500, MinimumLength = 1)]
    public required string Content { get; set; }
    
    
    public static void ConfigureModel(ModelBuilder builder)
    {
        var entity = builder.Entity<Note>();
        
        entity.HasOne(n => n.Patient)
            .WithMany()
            .HasForeignKey(n => n.PatientId)
            .OnDelete(DeleteBehavior.Cascade);
        
        entity.ToTable(b =>
        {
            b.HasCheckConstraint("CK_Note_Content_NotEmpty", "LEN([Content]) > 0");
            b.HasCheckConstraint("CK_PatientHasPatientRole", "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");
        });
    }
}