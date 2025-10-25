using System.Reflection;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Application;
using RevaliNow.Server.Services;

namespace RevaliNow.Server.Seeders;

public abstract class ExcelBasedSeeder: ISeeder
{
    
    public abstract Task SeedAsync(ApplicationDbContext context, IServiceProvider serviceProvider);
    
    protected XLWorkbook GetWorkbook()
    {
        var assembly = Assembly.GetExecutingAssembly();

        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith("eindopdracht-data.xlsx", StringComparison.OrdinalIgnoreCase));

        if (resourceName == null)
            throw new InvalidOperationException("Embedded resource 'eindopdracht-data.xlsx' not found. Ensure file is marked as EmbeddedResource.");

        var resourceStream = assembly.GetManifestResourceStream(resourceName);
        if (resourceStream == null) throw new InvalidOperationException("Failed to open embedded resource stream.");

        // Copy to a memory stream so the workbook does not reference a stream that will be disposed
        var ms = new System.IO.MemoryStream();
        resourceStream.CopyTo(ms);
        ms.Position = 0;

        return new XLWorkbook(ms);
    }
}