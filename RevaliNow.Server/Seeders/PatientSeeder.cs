using Microsoft.AspNetCore.Identity;
using RevaliNow.Server.Application;
using RevaliNow.Server.Models;

namespace RevaliNow.Server.Seeders;

[Seeder(2)]
public class PatientSeeder : ExcelBasedSeeder
{
    public override async Task SeedAsync(ApplicationDbContext context, IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = serviceProvider.GetRequiredService<ILogger<PatientSeeder>>();

        using var workbook = GetWorkbook();
        var usersheet = workbook.Worksheet("Patienten");
        if (usersheet == null)
            throw new InvalidOperationException("Worksheet 'Patienten' not found in the Excel file.");

        var rows = usersheet.RowsUsed().Skip(1).ToList();
        logger.LogInformation("Found {RowCount} rows to seed (excluding header)", rows.Count);

        foreach (var row in rows) // Skip header row
        {
            var oldIdStr = row.Cell(1).GetString()?.Trim() ?? string.Empty;
            var firstName = row.Cell(2).GetString()?.Trim() ?? string.Empty;
            var lastName = row.Cell(3).GetString()?.Trim() ?? string.Empty;
            var birthDateStr = row.Cell(4).GetString()?.Trim() ?? string.Empty;
            var address = row.Cell(5).GetString()?.Trim() ?? string.Empty;
            var phoneNumber = row.Cell(6).GetString()?.Trim() ?? string.Empty;
            var email = row.Cell(7).GetString()?.Trim() ?? string.Empty;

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

            // Parse birth date
            if (!DateTime.TryParse(birthDateStr, out var birthDate))
            {
                logger.LogWarning("Invalid BirthDate: '{BirthDateStr}' for {Email}", birthDateStr, email);
                continue;
            }

            // Parse address into street name, house number, and suffix
            var addressParts = address.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (addressParts.Length == 0)
            {
                logger.LogWarning("Invalid Address: '{Address}' for {Email}", address, email);
                continue;
            }

            var streetName = string.Join(" ", addressParts.Take(addressParts.Length - 1));
            var housePart = addressParts.Last();
            var numberStr = new string(housePart.TakeWhile(char.IsDigit).ToArray());
            var houseNumberSuffix = housePart.Substring(numberStr.Length);
            if (!uint.TryParse(numberStr, out var houseNumber))
            {
                logger.LogWarning("Invalid HouseNumber in Address: '{Address}' for {Email}", address, email);
                continue;
            }

            var user = new ApplicationUser
            {
                Email = email,
                UserName = email,
                FirstName = firstName,
                LastName = lastName,
                BirthDate = birthDate,
                StreetName = streetName,
                HouseNumber = houseNumber,
                HouseNumberSuffix = string.IsNullOrWhiteSpace(houseNumberSuffix) ? null : houseNumberSuffix,
                OldId = oldId,
                PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber
            };

            logger.LogInformation("Seeding patient: {Email}", email);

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

            var addRoleResult = await userManager.AddToRoleAsync(user, ApplicationRoles.Patient.ToString());
            if (!addRoleResult.Succeeded)
                logger.LogError("Failed to add role to user {Email}: {Errors}", email,
                    string.Join(", ", addRoleResult.Errors.Select(e => e.Description)));
            else
                logger.LogInformation("Successfully seeded user {Email}", email);
        }
    }
}