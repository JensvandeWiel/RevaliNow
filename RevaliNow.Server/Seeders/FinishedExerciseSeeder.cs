using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Application;
using RevaliNow.Server.Models;

namespace RevaliNow.Server.Seeders;

[Seeder(7)]
public class FinishedExerciseSeeder: ExcelBasedSeeder
{
    public override async Task SeedAsync(ApplicationDbContext context, IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<ExerciseSeeder>>();

        if (await context.FinishedExercises.AnyAsync())
        {
            logger.LogInformation("FinishedExercises already exist. Skipping seeding.");
            return;
        }

        using var workbook = GetWorkbook();
        var sheet = workbook.Worksheet("Uitgevoerde-oefeningen");
        if (sheet == null)
            throw new InvalidOperationException("Worksheet 'Uitgevoerde-oefeningen' not found in the Excel file.");
        var rows = sheet.RowsUsed().Skip(1)
            .OrderBy(r => 
            {
                var idStr = r.Cell(2).GetString()?.Trim() ?? string.Empty;
                return int.TryParse(idStr, out var id) ? id : int.MaxValue;
            })
            .ThenBy(r => 
            {
                var dateStr = r.Cell(3).GetString()?.Trim() ?? string.Empty;
                return DateTime.TryParse(dateStr, out var date) ? date : DateTime.MinValue;
            })
            .ToList();
        
        FinishedExercise[] existingFinishedExercises = [];
        
        foreach (var row in rows)
        {
            var exercisePlanIdStr = row.Cell(2).GetString()?.Trim() ?? string.Empty;
            var completionDateStr = row.Cell(3).GetString()?.Trim() ?? string.Empty;

            if (!int.TryParse(exercisePlanIdStr, out var exercisePlanId) ||
                !DateTime.TryParse(completionDateStr, out var completionDate))
            {
                logger.LogWarning(
                    "Skipping row due to invalid data: ExercisePlanId='{ExercisePlanId}', CompletionDate='{CompletionDate}'",
                    exercisePlanIdStr, completionDateStr);
                continue;
            }
            
            var existingFinishedExercise = existingFinishedExercises.FirstOrDefault(fe =>
                fe.ExercisePlanId == exercisePlanId &&
                fe.CompletionDate.Date == completionDate.Date);
            if (existingFinishedExercise != null)
            {
                existingFinishedExercise.CompletedFrequencyPerDay++;
                continue;
            }
            var finishedExercise = new FinishedExercise
            {
                ExercisePlanId = exercisePlanId,
                CompletionDate = completionDate,
                CompletedFrequencyPerDay = 1
            };
            
            existingFinishedExercises = existingFinishedExercises.Append(finishedExercise).ToArray();
        }

        foreach (var finishedExercise in existingFinishedExercises)
        {
            await context.FinishedExercises.AddAsync(finishedExercise);
        }


        logger.LogInformation("Found {RowCount} rows to seed (excluding header)", rows.Count);

        await context.SaveChangesAsync();
        logger.LogInformation("FinishedExercises seeding completed successfully.");
    }
}