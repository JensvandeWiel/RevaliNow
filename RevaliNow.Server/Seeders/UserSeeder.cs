using Microsoft.AspNetCore.Identity;
using RevaliNow.Server.Application;
using RevaliNow.Server.Models;

namespace RevaliNow.Server.Seeders;

[Seeder(4)]
public class UserSeeder : ExcelBasedSeeder
{
    public override async Task SeedAsync(ApplicationDbContext context, IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = serviceProvider.GetRequiredService<ILogger<PatientSeeder>>();

        using var workbook = GetWorkbook();
        var usersheet = workbook.Worksheet("Gebruikers");
        if (usersheet == null)
            throw new InvalidOperationException("Worksheet 'Gebruikers' not found in the Excel file.");

        var rows = usersheet.RowsUsed().Skip(1).ToList();
        logger.LogInformation("Found {RowCount} rows to seed (excluding header)", rows.Count);

        foreach (var row in rows) // Skip header row
        {
            var oldIdStr = row.Cell(1).GetString()?.Trim() ?? string.Empty;
            var firstName = row.Cell(5).GetString()?.Trim() ?? string.Empty;
            var lastName = row.Cell(6).GetString()?.Trim() ?? string.Empty;
            var email = row.Cell(2).GetString();
            var role = row.Cell(4).GetString()?.Trim() ?? string.Empty;
            if (role != "Revalidatiearts")
            {
                logger.LogInformation("Skipping user with role {Role}", role);
                continue;
            }
            if (email == null)
            {
                email = string.Empty;
            }
            else
            {
                email = email.Trim() + "@example.com";
            }

            if (string.IsNullOrEmpty(oldIdStr) || string.IsNullOrEmpty(email))
            {
                logger.LogWarning("Skipping row due to missing OldId or Email: OldId='{OldId}', Email='{Email}'",
                    oldIdStr, email);
                continue;
            }

            // Parse oldId
            if (!int.TryParse(oldIdStr, out var oldId))
            {
                logger.LogWarning("Invalid OldId: '{OldIdStr}'", oldIdStr);
                continue;
            }

            var existingUser = await userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                logger.LogInformation("User with email {Email} already exists, skipping", email);
                continue;
            }
            var birthDate = DateTime.Now.AddYears(-30);


            var streetName = "Revalidatiestraat";
            uint houseNumber = 1;

            var user = new ApplicationUser
            {
                Email = email,
                UserName = email,
                FirstName = firstName,
                LastName = lastName,
                BirthDate = birthDate,
                StreetName = streetName,
                HouseNumber = houseNumber,
                HouseNumberSuffix = null,
                OldId = oldId,
                PhoneNumber = "0612345678"
            };

            logger.LogInformation("Seeding User: {Email}", email);

            // Use a default password since not provided in sheet
            var defaultPassword = "DefaultPassword123!";
            // Hash the default password and set PasswordHash directly so seeding is not blocked by password validators
            user.PasswordHash = userManager.PasswordHasher.HashPassword(user, defaultPassword);

            var createResult = await userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                logger.LogError("Failed to create user {Email}: {Errors}", email,
                    string.Join(", ", createResult.Errors.Select(e => e.Description)));
                continue;
            }

            var addRoleResult = await userManager.AddToRoleAsync(user, ApplicationRoles.RevalidationDoctor.ToString());
            if (!addRoleResult.Succeeded)
                logger.LogError("Failed to add role to user {Email}: {Errors}", email,
                    string.Join(", ", addRoleResult.Errors.Select(e => e.Description)));
            else
                logger.LogInformation("Successfully seeded user {Email}", email);
        }
    }
}