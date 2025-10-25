using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Application;

namespace RevaliNow.Server.Services;

public interface ISeeder
{
    Task SeedAsync(ApplicationDbContext context, IServiceProvider serviceProvider);
}