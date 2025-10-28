using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Models;

namespace RevaliNow.Server.Application;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
        base(options)
    {
    }

    public DbSet<PainIndication> PainIndications { get; set; }
    public DbSet<Exercise> Exercises { get; set; }
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        PainIndication.ConfigureModel(builder);
        Exercise.ConfigureModel(builder);
        base.OnModelCreating(builder);
    }
}