using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Models;

namespace RevaliNow.Server.Application;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
        base(options)
    {
    }

    public DbSet<PainIndication> PainIndications { get; set; }
    public DbSet<Exercise> Exercises { get; set; }
    public DbSet<ExercisePlan> ExercisePlans { get; set; }
    public DbSet<FinishedExercise> FinishedExercises { get; set; }
    public DbSet<ExercisesPerDayView> ExercisesPerDay { get; set; }
    public DbSet<PatientRevalidationDoctor> PatientRevalidationDoctors { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Note> Notes { get; set; }
    
    public DbSet<AuditLog> AuditLogs { get; set; }
    
    public static bool IsUserInRole(string userId, string roleName) => throw new NotSupportedException();

    public static bool IsValidURL(string url) => throw new NotSupportedException();
    public static bool IsCompletedFrequencyValid(int exercisePlanId, uint completedFrequencyPerDay) => throw new NotSupportedException();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        PainIndication.ConfigureModel(builder);
        Exercise.ConfigureModel(builder);
        ExercisePlan.ConfigureModel(builder);
        FinishedExercise.ConfigureModel(builder);
        ExercisesPerDayView.ConfigureModel(builder);
        PatientRevalidationDoctor.ConfigureModel(builder);
        Appointment.ConfigureModel(builder);
        Note.ConfigureModel(builder);
        AuditLog.ConfigureModel(builder);
        base.OnModelCreating(builder);
        builder.HasDbFunction(typeof(ApplicationDbContext).GetMethod(nameof(IsUserInRole),
                new[] { typeof(string), typeof(string) }))
            .HasName("fnIsUserInRole");
        builder.HasDbFunction(typeof(ApplicationDbContext).GetMethod(nameof(IsValidURL),
                new[] { typeof(string) }))
            .HasName("fnIsValidURL");
        builder.HasDbFunction(typeof(ApplicationDbContext).GetMethod(nameof(IsCompletedFrequencyValid),
                new[] { typeof(int),  typeof(uint) }))
            .HasName("fnIsCompletedFrequencyValid");
    }
}