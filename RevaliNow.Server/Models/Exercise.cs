using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RevaliNow.Server.Models;

public class Exercise
{
    public int Id { get; set; }
    [StringLength(255)]
    public required string Name { get; set; }
    [StringLength(255)]
    public required string Description { get; set; }
    [StringLength(255)]
    public required string VideoUrl { get; set; }
    
    public static void ConfigureModel(ModelBuilder builder)
    {
        var entity = builder.Entity<Exercise>();
        
        entity.ToTable(b =>
        {
            b.IsTemporal();
            b.HasCheckConstraint("CK_Name_NotEmpty", "LEN([Name]) > 0");
            b.HasCheckConstraint("CK_Description_NotEmpty", "LEN([Description]) > 0");
            b.HasCheckConstraint("CK_VideoUrl_Valid", "dbo.fnIsValidURL([VideoUrl]) = 1");
        });
    }
}