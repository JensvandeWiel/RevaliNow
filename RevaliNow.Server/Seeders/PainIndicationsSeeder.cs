using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using RevaliNow.Server.Application;
using RevaliNow.Server.Models;

namespace RevaliNow.Server.Seeders;

[Seeder(3)]
public class PainIndicationsSeeder : ExcelBasedSeeder
{
    public override async Task SeedAsync(ApplicationDbContext context, IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<PainIndicationsSeeder>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (await context.PainIndications.AnyAsync())
        {
            logger.LogInformation("Pain indications already exist. Skipping seeding.");
            return;
        }

        using var workbook = GetWorkbook();
        var sheet = workbook.Worksheet("PijnIndicaties");
        if (sheet == null)
            throw new InvalidOperationException("Worksheet 'PijnIndicaties' not found in the Excel file.");

        var rows = sheet.RowsUsed().Skip(1).ToList();
        logger.LogInformation("Found {RowCount} rows to seed (excluding header)", rows.Count);

        foreach (var row in rows)
        {
            var patientOldIdStr = row.Cell(2).GetString()?.Trim() ?? string.Empty;
            var indicationDateStr = row.Cell(3).GetString()?.Trim() ?? string.Empty;
            var painLevelStr = row.Cell(4).GetString()?.Trim() ?? string.Empty;
            var explanation = row.Cell(5).GetString()?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(patientOldIdStr) ||
                string.IsNullOrEmpty(indicationDateStr) || string.IsNullOrEmpty(painLevelStr) ||
                string.IsNullOrEmpty(explanation))
            {
                logger.LogWarning("Skipping row due to missing required fields: PatientOldId='{PatientOldId}', IndicationDate='{IndicationDate}', PainLevel='{PainLevel}', Explanation='{Explanation}'",
                    patientOldIdStr, indicationDateStr, painLevelStr, explanation);
                continue;
            }
            
            // Parse fields
            if (!int.TryParse(patientOldIdStr, out var patientOldId))
            {
                logger.LogWarning("Invalid PatientOldId: '{PatientOldIdStr}'", patientOldIdStr);
                continue;
            }

            if (!DateTime.TryParse(indicationDateStr, out var indicationDate))
            {
                logger.LogWarning("Invalid IndicationDate: '{IndicationDateStr}'", indicationDateStr);
                continue;
            }
            
            if (!int.TryParse(painLevelStr, out var painLevel))
            {
                logger.LogWarning("Invalid PainLevel: '{PainLevelStr}'", painLevelStr);
                continue;
            }
            
            // Get patient by old id
            var patient = await context.Users.FirstOrDefaultAsync(p => p.OldId == patientOldId);
            if (patient == null)
            {
                logger.LogWarning("No patient found with OldId: {PatientOldId}", patientOldId);
                continue;
            }

            // Ensure the found user actually has the Patient role
            var isPatientRole = await userManager.IsInRoleAsync(patient, ApplicationRoles.Patient.ToString());
            if (!isPatientRole)
            {
                logger.LogWarning("User with OldId={PatientOldId} has no '{Role}' role. Skipping.", patientOldId, ApplicationRoles.Patient.ToString());
                continue;
            }
            
            var painIndication = new Models.PainIndication
            {
                PatientId = patient.Id,
                CreatedAt = indicationDate,
                PainLevel = painLevel,
                Explanation = explanation
            };
            
            context.PainIndications.Add(painIndication);
            await context.SaveChangesAsync();
            
            logger.LogInformation("Added PainIndication for PatientOldId={PatientOldId}", patientOldId);
        }
    }
}