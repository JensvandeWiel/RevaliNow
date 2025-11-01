using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RevaliNow.Server.Models;

public class Appointment
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public uint DurationInMinutes { get; set; }
    [StringLength(100)]
    public string AppointmentType { get; set; }
    public string PatientId { get; set; }
    public string RevalidationDoctorId { get; set; }
    public ApplicationUser? Patient { get; set; }
    public ApplicationUser? RevalidationDoctor { get; set; }
    
    [StringLength(50)]
    public string Status { get; set; } = "Scheduled";

    public static void ConfigureModel(ModelBuilder builder)
    {
        var entity = builder.Entity<Appointment>();
        entity.HasOne((ep) => ep.Patient)
            .WithMany()
            .HasForeignKey(ep => ep.PatientId)
            .OnDelete(DeleteBehavior.Cascade);
        
        entity.HasOne((ep) => ep.RevalidationDoctor)
            .WithMany()
            .HasForeignKey(ep => ep.RevalidationDoctorId)
            .OnDelete(DeleteBehavior.NoAction);
        
        entity.ToTable(b =>
        {
            b.HasCheckConstraint("CK_Appointment_PatientAndDoctorDiffer", "[RevalidationDoctorId] <> [PatientId]");
            b.HasCheckConstraint("CK_Appointment_AppointmentType_NotEmpty", "LEN([AppointmentType]) > 0");
            b.HasCheckConstraint("CK_PatientHasPatientRole", "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");
            b.HasCheckConstraint("CK_RevalidationDoctorHasDoctorRole", "dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1");
            
            b.HasTrigger("TR_Appointment_Insert_CheckDateInFuture");
        });
    }
}