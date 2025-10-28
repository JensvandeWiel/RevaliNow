using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RevaliNow.Server.Models;

public class ExercisePlan
{
    public int Id { get; set; }
    
    public string PatientId { get; set; }
    public ApplicationUser Patient { get; set; }
    
    public int ExerciseId { get; set; }
    public Exercise Exercise { get; set; }
    
    public string RevalidationDoctorId { get; set; }
    public ApplicationUser RevalidationDoctor { get; set; }
    
    public required DateTime StartDate { get; set; }
    public required DateTime EndDate { get; set; }
    
    public uint Repetitions { get; set; }
    public uint Sets { get; set; }
    public uint FrequencyPerDay { get; set; }
    
    [StringLength(500)]
    public string? Notes { get; set; } = string.Empty;


    public static void ConfigureModel(ModelBuilder builder)
    {
        var entity = builder.Entity<ExercisePlan>();
        
        entity.ToTable(b =>
        {
            b.HasCheckConstraint("CK_ExercisePlan_StartDate_Before_EndDate", "[StartDate] < [EndDate]");
            b.HasCheckConstraint("CK_PatientHasPatientRole", "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");
            b.HasCheckConstraint("CK_RevalidationDoctorHasDoctorRole", "dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1");
            b.HasCheckConstraint("CK_RevalidationDoctorAndPatientDiffer", "[RevalidationDoctorId] <> [PatientId]");
            b.HasCheckConstraint("CK_Repetitions_Positive", "[Repetitions] > 0");
            b.HasCheckConstraint("CK_Sets_Positive", "[Sets] > 0");
            b.HasCheckConstraint("CK_FrequencyPerDay_Positive", "[FrequencyPerDay] > 0");
            b.HasCheckConstraint("CK_Notes_NotEmptyWhenNotNull", "([Notes] IS NULL) OR (LEN([Notes]) > 0)");
        });

        entity.HasIndex(ep => ep.PatientId);

        // Configure the Patient foreign key with CASCADE delete
        entity.HasOne(ep => ep.Patient)
            .WithMany()
            .HasForeignKey(ep => ep.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure the RevalidationDoctor foreign key with NO ACTION to prevent cascade cycles
        entity.HasOne(ep => ep.RevalidationDoctor)
            .WithMany()
            .HasForeignKey(ep => ep.RevalidationDoctorId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}