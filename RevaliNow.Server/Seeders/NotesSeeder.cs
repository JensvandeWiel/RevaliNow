using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Application;
using RevaliNow.Server.Models;

namespace RevaliNow.Server.Seeders;

[Seeder(9)]
public class NotesSeeder: ExcelBasedSeeder
{
    public override async Task SeedAsync(ApplicationDbContext context, IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<AppointmentSeeder>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        
        if (await context.Notes.AnyAsync())
        {
            logger.LogInformation("Notes already exist. Skipping seeding.");
            return;
        }
        
        using var workbook = GetWorkbook();
        var sheet = workbook.Worksheet("Notities");
        if (sheet == null)
            throw new InvalidOperationException("Worksheet 'Notities' not found in the Excel file.");
        var rows = sheet.RowsUsed().Skip(1).ToList();
        logger.LogInformation("Found {RowCount} rows to seed (excluding header)", rows.Count);
        
        // Disable trigger
        
        foreach (var row in rows)
        {
            var patientOldIdStr = row.Cell(2).GetString()?.Trim() ?? string.Empty;
            var createdAtStr = row.Cell(4).GetString()?.Trim() ?? string.Empty;
            var content = row.Cell(5).GetString()?.Trim() ?? string.Empty;
            
            if (string.IsNullOrEmpty(patientOldIdStr) ||
                string.IsNullOrEmpty(createdAtStr) ||
                string.IsNullOrEmpty(content))
            {
                logger.LogWarning("Skipping row due to missing required fields: PatientOldId='{PatientOldId}', CreatedAt='{CreatedAt}', Content='{Content}'",
                    patientOldIdStr, createdAtStr, content);
                continue;
            }
            
            // Parse fields
            if (!int.TryParse(patientOldIdStr, out var patientOldId))
            {
                logger.LogWarning("Invalid PatientOldId: '{PatientOldIdStr}'", patientOldIdStr);
                continue;
            }
            
            if (!DateTime.TryParse(createdAtStr, out var createdAt))
            {
                logger.LogWarning("Invalid CreatedAt: '{CreatedAtStr}'", createdAtStr);
                continue;
            }
            
            var patient = await context.Users.Where(p => ApplicationDbContext.IsUserInRole(p.Id, nameof(ApplicationRoles.Patient))).FirstOrDefaultAsync(u => u.OldId == patientOldId);
            if (patient == null)
            {
                logger.LogWarning("No user found with OldId: '{PatientOldId}'", patientOldId);
                continue;
            }
            
            var note = new Note
            {
                PatientId = patient.Id,
                CreatedAt = createdAt,
                Content = content
            };
            
            context.Notes.Add(note);
        }
        await context.SaveChangesAsync();
        logger.LogInformation("Seeding notes completed.");
    }
}