using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Application;
using RevaliNow.Server.Models;

namespace RevaliNow.Server.Seeders;

[Seeder(8)]
public class AppointmentSeeder: ExcelBasedSeeder
{
    public override async Task SeedAsync(ApplicationDbContext context, IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<AppointmentSeeder>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        
        if (await context.Appointments.AnyAsync())
        {
            logger.LogInformation("Appointments already exist. Skipping seeding.");
            return;
        }
        
        using var workbook = GetWorkbook();
        var sheet = workbook.Worksheet("Afspraken");
        if (sheet == null)
            throw new InvalidOperationException("Worksheet 'Afspraken' not found in the Excel file.");
        var rows = sheet.RowsUsed().Skip(1).ToList();
        logger.LogInformation("Found {RowCount} rows to seed (excluding header)", rows.Count);
        
        // Disable trigger
        await context.Database.ExecuteSqlRawAsync("ALTER TABLE [dbo].[Appointments] DISABLE TRIGGER [TR_Appointments_Insert_CheckDateInFuture];");

        foreach (var row in rows)
        {
            var dateStr = row.Cell(4).GetString()?.Trim() ?? string.Empty;
            var durationStr = row.Cell(5).GetString()?.Trim() ?? string.Empty;
            var appointmentType = row.Cell(6).GetString()?.Trim() ?? string.Empty;
            var patientOldIdStr = row.Cell(1).GetString()?.Trim() ?? string.Empty;
            var doctorOldIdStr = row.Cell(3).GetString()?.Trim() ?? string.Empty;
            var status = row.Cell(7).GetString()?.Trim() ?? string.Empty;
            
            if (string.IsNullOrEmpty(dateStr) ||
                string.IsNullOrEmpty(durationStr) ||
                string.IsNullOrEmpty(appointmentType) ||
                string.IsNullOrEmpty(patientOldIdStr) ||
                string.IsNullOrEmpty(doctorOldIdStr))
            {
                logger.LogWarning("Skipping row due to missing required fields: Date='{Date}', Duration='{Duration}', AppointmentType='{AppointmentType}', PatientOldId='{PatientOldId}', DoctorOldId='{DoctorOldId}'",
                    dateStr, durationStr, appointmentType, patientOldIdStr, doctorOldIdStr);
                continue;
            }
            
            // Parse fields
            if (!DateTime.TryParse(dateStr, out var date))
            {
                logger.LogWarning("Invalid Date: '{DateStr}'", dateStr);
                continue;
            }
            
            if (!uint.TryParse(durationStr, out var durationInMinutes))
            {
                logger.LogWarning("Invalid DurationInMinutes: '{DurationStr}'", durationStr);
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
            
            // Make appointment status english consistent with model default
            if (status.Equals("Gepland", StringComparison.OrdinalIgnoreCase))
                status = "Scheduled";
            if (status.Equals("Afgerond", StringComparison.OrdinalIgnoreCase))
                status = "Completed";
            
            // Get patient by old id
            var patient = await context.Users.Where((u) => ApplicationDbContext.IsUserInRole(u.Id, nameof(ApplicationRoles.Patient)))
                .FirstOrDefaultAsync(p => p.OldId == patientOldId);
            if (patient == null)
            {
                logger.LogWarning("No patient found with OldId: {PatientOldId}", patientOldId.ToString());
                continue;
            }
            
            // Get doctor by old id
            var doctor = await context.Users.Where((u) => ApplicationDbContext.IsUserInRole(u.Id, nameof(ApplicationRoles.RevalidationDoctor)))
                .FirstOrDefaultAsync(d => d.OldId == doctorOldId);
            if (doctor == null)
            {
                logger.LogWarning("No revalidation doctor found with OldId: {DoctorOldId}", doctorOldId.ToString());
                continue;
            }
            
            var appointment = new Appointment
            {
                Date = date,
                DurationInMinutes = durationInMinutes,
                AppointmentType = appointmentType,
                PatientId = patient.Id,
                RevalidationDoctorId = doctor.Id,
                Status = string.IsNullOrEmpty(status) ? "Scheduled" : status
            };
            
            context.Appointments.Add(appointment);
            logger.LogInformation("Added Appointment for PatientOldId={PatientOldId} with DoctorOldId={DoctorOldId}", patientOldId, doctorOldId);
        }
        await context.SaveChangesAsync();
        
        // Re-enable trigger
        await context.Database.ExecuteSqlRawAsync("ALTER TABLE [dbo].[Appointments] ENABLE TRIGGER [TR_Appointments_Insert_CheckDateInFuture];");
        
        logger.LogInformation("Seeded {AppointmentCount} appointments.", rows.Count);
    }
}