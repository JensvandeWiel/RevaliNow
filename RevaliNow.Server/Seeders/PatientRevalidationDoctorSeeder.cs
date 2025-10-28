using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Application;

namespace RevaliNow.Server.Seeders;
[Seeder(8)]
public class PatientRevalidationDoctorSeeder: ExcelBasedSeeder
{
    public async override Task SeedAsync(ApplicationDbContext context, IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<PatientRevalidationDoctorSeeder>>();
        
        if (await context.PatientRevalidationDoctors.AnyAsync())
        {
            logger.LogInformation("Patient-Revalidation Doctor mappings already exist. Skipping seeding.");
            return;
        }
        
        using var workbook = GetWorkbook();
        var sheet = workbook.Worksheet("Revalidatieartsen");
        if (sheet == null)
            throw new InvalidOperationException("Worksheet 'Revalidatieartsen' not found in the Excel file.");
        
        var rows = sheet.RowsUsed().Skip(1).ToList();
        logger.LogInformation("Found {RowCount} rows to seed (excluding header)", rows.Count);
        
        foreach (var row in rows)
        {
            var patientOldIdStr = row.Cell(2).GetString()?.Trim() ?? string.Empty;
            var doctorOldIdStr = row.Cell(3).GetString()?.Trim() ?? string.Empty;
            
            // Parse to id's to integer
            if (string.IsNullOrEmpty(patientOldIdStr) ||
                string.IsNullOrEmpty(doctorOldIdStr))
            {
                logger.LogWarning("Skipping row due to missing required fields: PatientId='{PatientId}', DoctorId='{DoctorId}'",
                    patientOldIdStr, doctorOldIdStr);
                continue;
            }
            
            if (!int.TryParse(patientOldIdStr, out var patientOldId))
            {
                logger.LogWarning("Invalid PatientOldId: '{PatientOldIdStr}'", patientOldIdStr);
                continue;
            }
            
            if (!int.TryParse(doctorOldIdStr, out var doctorOldId))
            {
                logger.LogWarning("Invalid DoctorOldId: '{DoctorOldIdStr}'", doctorOldIdStr);
                continue;
            }
            
            // Find existing patient
            var patient = await context.Users.Where(u => ApplicationDbContext.IsUserInRole(u.Id, ApplicationRoles.Patient.ToString())).Where(p => p.OldId == patientOldId).FirstOrDefaultAsync();
            if (patient == null)
            {
                logger.LogWarning("Patient not found for OldId: '{PatientOldId}'", patientOldId);
                continue;
            }
            // Find existing doctor
            var doctor = await context.Users.Where(u => ApplicationDbContext.IsUserInRole(u.Id, ApplicationRoles.RevalidationDoctor.ToString())).Where(d => d.OldId == doctorOldId).FirstOrDefaultAsync();
            if (doctor == null)
            {
                logger.LogWarning("Revalidation Doctor not found for OldId: '{DoctorOldId}' ", doctorOldId);
                continue;
            }
            // Create mapping
            var mapping = new Models.PatientRevalidationDoctor
            {
                PatientId = patient.Id,
                RevalidationDoctorId = doctor.Id,
            };

            context.PatientRevalidationDoctors.Add(mapping);
            logger.LogInformation("Added Patient-Revalidation Doctor mapping: PatientId='{PatientId}', DoctorId='{DoctorId}'",
                patientOldIdStr, doctorOldIdStr);
        }
        
        await context.SaveChangesAsync();
    }
}