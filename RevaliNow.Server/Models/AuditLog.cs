using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RevaliNow.Server.Models;

public class AuditLog
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; }
    public required string  ApplicationUserId { get; set; }
    [StringLength(2000)]
    public required string Action {get; set; }
    
    public static void ConfigureModel(ModelBuilder builder)
    {
        builder.Entity<AuditLog>(entity =>
        {
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => e.ApplicationUserId);
            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(e => e.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}