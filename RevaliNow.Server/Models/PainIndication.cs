using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RevaliNow.Server.Models;

[Index(nameof(PatientId))]
[Index(nameof(CreatedAt))]
public class PainIndication
{
    public int Id { get; set; }

    [ForeignKey(nameof(Patient))]
    public string PatientId { get; set; }

    public ApplicationUser? Patient { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int PainLevel { get; set; }
    
    [StringLength(250)]
    public string? Explanation { get; set; }
    
    public static void ConfigureModel(ModelBuilder builder)
    {
        builder.Entity<PainIndication>(entity =>
        {
            entity.ToTable("PainIndications", tb =>
            {
                tb.HasTrigger("TR_PainIndication_Insert_Audit");
                tb.HasTrigger("TR_PainIndication_Update_Audit");
                tb.HasTrigger("TR_PainIndication_Delete_Audit");
                tb.HasCheckConstraint("CK_PainLevel_Range", "[PainLevel] >= 0 AND [PainLevel] <= 10");
                tb.HasCheckConstraint("CK_PatientHasPatientRole", "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");
            });
        });
    }
}