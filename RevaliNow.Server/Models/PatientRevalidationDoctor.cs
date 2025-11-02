using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace RevaliNow.Server.Models;

[Index(nameof(PatientId))]
[Index(nameof(RevalidationDoctorId))]
[PrimaryKey(nameof(PatientId), nameof(RevalidationDoctorId))]
public class PatientRevalidationDoctor
{
    [ForeignKey(nameof(Patient))]
    public string PatientId { get; set; }
    public ApplicationUser Patient { get; set; }

    [ForeignKey(nameof(RevalidationDoctor))]
    public string RevalidationDoctorId { get; set; }
    public ApplicationUser RevalidationDoctor { get; set; }


    public static void ConfigureModel(ModelBuilder builder)
    {
        var entity = builder.Entity<PatientRevalidationDoctor>();

        entity.ToTable(b =>
        {
            b.IsTemporal();
            b.HasCheckConstraint("CK_PatientHasPatientRole", "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");
            b.HasCheckConstraint("CK_RevalidationDoctorHasDoctorRole", "dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1");
            b.HasCheckConstraint("CK_PatientAndDoctorDiffer", "[PatientId] <> [RevalidationDoctorId]");
        });
        
        entity
            .HasOne(prd => prd.Patient)
            .WithMany(u => u.RevalidationDoctorsJoin) // patient's join collection
            .HasForeignKey(prd => prd.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        entity
            .HasOne(prd => prd.RevalidationDoctor)
            .WithMany(u => u.PatientsJoin) // doctor's join collection
            .HasForeignKey(prd => prd.RevalidationDoctorId)
            .OnDelete(DeleteBehavior.NoAction);

    }
}
