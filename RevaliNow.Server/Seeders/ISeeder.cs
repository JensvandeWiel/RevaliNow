using Microsoft.EntityFrameworkCore;

namespace RevaliNow.Server.Services;

public interface ISeeder
{
    Task SeedAsync(DbContext context, IServiceProvider serviceProvider);
}