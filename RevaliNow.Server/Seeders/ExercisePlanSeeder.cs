using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Application;
using RevaliNow.Server.Models;

namespace RevaliNow.Server.Seeders;

[Seeder(6)]
public class ExercisePlanSeeder : ExcelBasedSeeder
{
    public override async Task SeedAsync(ApplicationDbContext context, IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<ExerciseSeeder>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (await context.ExercisePlans.AnyAsync())
        {
            logger.LogInformation("ExercisePlans already exist. Skipping seeding.");
            return;
        }

        using var workbook = GetWorkbook();
        var sheet = workbook.Worksheet("Oefenplannen");
        if (sheet == null)
            throw new InvalidOperationException("Worksheet 'Oefenplannen' not found in the Excel file.");
        var rows = sheet.RowsUsed().Skip(1).ToList();
        logger.LogInformation("Found {RowCount} rows to seed (excluding header)", rows.Count);

        foreach (var row in rows)
        {
            var patientOldIdStr = row.Cell(2).GetString()?.Trim() ?? string.Empty;
            var exerciseIdStr = row.Cell(3).GetString()?.Trim() ?? string.Empty;
            var doctorOldIdStr = row.Cell(4).GetString()?.Trim() ?? string.Empty;
            var startDateStr = row.Cell(5).GetString()?.Trim() ?? string.Empty;
            var endDateStr = row.Cell(6).GetString()?.Trim() ?? string.Empty;
            var repetitionsStr = row.Cell(7).GetString()?.Trim() ?? string.Empty;
            var setsStr = row.Cell(8).GetString()?.Trim() ?? string.Empty;
            var frequencyStr = row.Cell(9).GetString()?.Trim() ?? string.Empty;
            var notes = row.Cell(10).GetString()?.Trim();

            if (!int.TryParse(patientOldIdStr, out var patientOldId) ||
                !int.TryParse(exerciseIdStr, out var exerciseId) ||
                !int.TryParse(doctorOldIdStr, out var doctorOldId) ||
                !DateTime.TryParse(startDateStr, out var startDate) ||
                !DateTime.TryParse(endDateStr, out var endDate) ||
                !uint.TryParse(repetitionsStr, out var repetitions) ||
                !uint.TryParse(setsStr, out var sets) ||
                !uint.TryParse(frequencyStr, out var frequencyPerDay))
            {
                logger.LogWarning(
                    "Skipping row due to invalid data: PatientOldId='{PatientOldId}', ExerciseId='{ExerciseId}', DoctorOldId='{DoctorOldId}'",
                    patientOldIdStr, exerciseIdStr, doctorOldIdStr);
                continue;
            }

            var patient = await context.Users.Where(p => p.OldId == patientOldId)
                .Where(p => ApplicationDbContext.IsUserInRole(p.Id, ApplicationRoles.Patient.ToString()))
                .FirstOrDefaultAsync();
            if (patient == null)
                logger.LogWarning("Patient with OldId '{PatientOldId}' not found or does not have 'Patient' role.",
                    patientOldId);
            
            var doctor = await context.Users.Where(d => d.OldId == doctorOldId)
                .Where(d => ApplicationDbContext.IsUserInRole(d.Id, ApplicationRoles.RevalidationDoctor.ToString()))
                .FirstOrDefaultAsync();
            if (doctor == null)
                logger.LogWarning("RevalidationDoctor with OldId '{DoctorOldId}' not found or does not have 'RevalidationDoctor' role.",
                    doctorOldId);
            var exercise = await context.Exercises.FindAsync(exerciseId);
            if (exercise == null)
                logger.LogWarning("Exercise with Id '{ExerciseId}' not found.", exerciseId);
            
            if (patient == null || doctor == null || exercise == null)
                continue;
            
            var exercisePlan = new ExercisePlan
            {
                PatientId = patient.Id,
                ExerciseId = exercise.Id,
                RevalidationDoctorId = doctor.Id,
                StartDate = startDate,
                EndDate = endDate,
                Repetitions = repetitions,
                Sets = sets,
                FrequencyPerDay = frequencyPerDay,
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes
            };
            
            await context.ExercisePlans.AddAsync(exercisePlan);
            await context.SaveChangesAsync();
            
            logger.LogInformation("Added ExercisePlan for PatientOldId='{PatientOldId}', ExerciseId='{ExerciseId}'",
                patientOldId, exerciseId);
        }
    }
}