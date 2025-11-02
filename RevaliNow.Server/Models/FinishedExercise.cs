using Microsoft.EntityFrameworkCore;

namespace RevaliNow.Server.Models;

public class FinishedExercise
{
    public int Id { get; set; }
    
    public int ExercisePlanId { get; set; }
    public ExercisePlan? ExercisePlan { get; set; }
    
    public required DateTime CompletionDate { get; set; } = DateTime.Now;
    
    public uint CompletedFrequencyPerDay { get; set; }
    
    public static void ConfigureModel(ModelBuilder builder)
    {
        var entity = builder.Entity<FinishedExercise>();

        entity.ToTable("FinishedExercises", tb =>
        {
            tb.HasTrigger("TR_FinishedExercise_Insert_Audit");
            tb.HasTrigger("TR_FinishedExercise_Update_Audit");
            tb.HasTrigger("TR_FinishedExercise_Delete_Audit");
            tb.HasCheckConstraint("CK_CompletedFrequencyPerDay_Positive", "[CompletedFrequencyPerDay] > 0");
            tb.HasCheckConstraint("CK_CompletedFrequencyPerDay_NotExceedPlanned", "dbo.fnIsCompletedFrequencyValid([ExercisePlanId], [CompletedFrequencyPerDay]) = 1");
        });
    }
}