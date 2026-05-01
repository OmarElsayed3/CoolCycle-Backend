using CoolCycle_Backend.Infrastructure.Database;
using CoolCycle_Backend.Infrastructure.Database.Seeders;
using Microsoft.EntityFrameworkCore;

namespace CoolCycle_Backend.Presentation.Extensions;

public static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();

        using ApplicationDbContext dbContext =
            scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        dbContext.Database.Migrate();
        
        // Seed identity data (roles)
        var seeder = scope.ServiceProvider.GetRequiredService<IdentitiesDataSeeder>();
        seeder.Seed(new List<KeyValuePair<string, string>>());
    }
}
