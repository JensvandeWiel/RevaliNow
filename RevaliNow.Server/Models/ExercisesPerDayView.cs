using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RevaliNow.Server.Models;

[Keyless]
[Table("vw_ExercisesPerDay")]
public class ExercisesPerDayView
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
    [Column(TypeName = "bit")]
    
    public bool IsCompleted { get; set; }

    // Navigation properties don't work with keyless entities in EF Core https://github.com/dotnet/efcore/issues/30331
    /*public ExercisePlan ExercisePlan { get; set; }

    public Exercise Exercise { get; set; }

    public ApplicationUser Patient { get; set; }

    public ApplicationUser RevalidationDoctor { get; set; }*/
    
    public static void ConfigureModel(ModelBuilder builder)
    {
        builder.Entity<ExercisesPerDayView>()
            .ToTable("vw_ExercisesPerDay", b => b.ExcludeFromMigrations())
            .HasNoKey();
    }
}
