using System.Reflection;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Application;
using RevaliNow.Server.Models;
using RevaliNow.Server.Services;

namespace RevaliNow.Server.Seeders;

[Seeder(2)]
public class UserSeeder: ISeeder
{
    public async Task SeedAsync(DbContext context, IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = serviceProvider.GetRequiredService<ILogger<UserSeeder>>();

        using var workbook = GetWorkbook();
        var usersheet = workbook.Worksheet("Patienten");
        if (usersheet == null)
            throw new InvalidOperationException("Worksheet 'Gebruikers' not found in the Excel file.");

        var rows = usersheet.RowsUsed().Skip(1).ToList();
        logger.LogInformation("Found {RowCount} rows to seed (excluding header)", rows.Count);

        foreach (var row in rows) // Skip header row
        {
            var oldIdStr = row.Cell(1).Value.ToString();
            var firstName = row.Cell(2).Value.ToString();
            var lastName = row.Cell(3).Value.ToString();
            var birthDateStr = row.Cell(4).Value.ToString();
            var address = row.Cell(5).Value.ToString();
            var phoneNumber = row.Cell(6).Value.ToString(); // Not used in model
            var email = row.Cell(7).Value.ToString();
            
            if (string.IsNullOrEmpty(oldIdStr) || string.IsNullOrEmpty(email))
            {
                logger.LogWarning("Skipping row due to missing OldId or Email: OldId='{OldId}', Email='{Email}'", oldIdStr, email);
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
                HouseNumberSuffix = houseNumberSuffix,
                OldId = oldId,
                PhoneNumber = phoneNumber
            };

            logger.LogInformation("Seeding patient: {Email}", email);

            // Use a default password since not provided in sheet
            var defaultPassword = "DefaultPassword123!";
            var result = await userManager.CreateAsync(user, defaultPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, ApplicationRoles.Patient.ToString());
                logger.LogInformation("Successfully seeded user {Email}", email);
            }
            else
            {
                logger.LogError("Failed to create user {Email}: {Errors}", email, string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }

    private XLWorkbook GetWorkbook()
    {
        var assembly = Assembly.GetExecutingAssembly();

        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith("eindopdracht-data.xlsx", StringComparison.OrdinalIgnoreCase));

        if (resourceName == null)
            throw new InvalidOperationException("Embedded resource 'eindopdracht-data.xlsx' not found. Ensure file is marked as EmbeddedResource.");

        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null) throw new InvalidOperationException("Failed to open embedded resource stream.");
        
        return new XLWorkbook(stream);
    }
}