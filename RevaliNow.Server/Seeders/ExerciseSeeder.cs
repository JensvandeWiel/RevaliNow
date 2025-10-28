using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Application;

namespace RevaliNow.Server.Seeders;

[Seeder(5)]
public class ExerciseSeeder: ExcelBasedSeeder
{
    public override async Task SeedAsync(ApplicationDbContext context, IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<ExerciseSeeder>>();

        if (await context.Exercises.AnyAsync())
        {
            logger.LogInformation("Exercises already exist. Skipping seeding.");
            return;
        }
        
        using var workbook = GetWorkbook();
        var sheet = workbook.Worksheet("Oefeningen");
        if (sheet == null)
            throw new InvalidOperationException("Worksheet 'Oefeningen' not found in the Excel file.");
        var rows = sheet.RowsUsed().Skip(1).ToList();
        logger.LogInformation("Found {RowCount} rows to seed (excluding header)", rows.Count);
        
        foreach (var row in rows)
        {
            var name = row.Cell(2).GetString()?.Trim() ?? string.Empty;
            var description = row.Cell(3).GetString()?.Trim() ?? string.Empty;
            var videoUrl = row.Cell(4).GetString()?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(description) ||
                string.IsNullOrEmpty(videoUrl))
            {
                logger.LogWarning("Skipping row due to missing required fields: Name='{Name}', Description='{Description}', VideoUrl='{VideoUrl}'",
                    name, description, videoUrl);
                continue;
            }

            var exercise = new Models.Exercise
            {
                Name = name,
                Description = description,
                VideoUrl = videoUrl
            };

            context.Exercises.Add(exercise);
            await context.SaveChangesAsync();
            logger.LogInformation("Added exercise: {Name}", name);
        }
    }
}