using System.Text.Json;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace CoolCycle_Backend.Infrastructure.Database.Seeders;

public class IdentitiesDataSeeder(
    ApplicationDbContext dbContext,
    ILogger<IdentitiesDataSeeder> logger,
    UserManager<User> userManager)
{
    private readonly string _seedingDataPath = Path.Combine(
        Path.GetDirectoryName(typeof(IdentitiesDataSeeder).Assembly.Location)!,
        "Database", "SeedingData");

    public void Seed(List<KeyValuePair<string, string>> permissions)
    {
        try
        {
            SeedRoles();
            SeedUsers();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding identity data");
            throw new Exception("An error occurred while seeding identity data", ex);
        }
    }

    private void SeedRoles()
    {
        if (dbContext.Roles.Any())
        {
            logger.LogInformation("Roles already seeded");
            return;
        }

        string rolesFilePath = Path.Combine(_seedingDataPath, "Roles.json");
        if (!File.Exists(rolesFilePath))
        {
            logger.LogWarning("Roles.json file not found at {FilePath}", rolesFilePath);
            return;
        }

        string rolesJson = File.ReadAllText(rolesFilePath);
        List<Role>? roles = JsonSerializer.Deserialize<List<Role>>(rolesJson);

        if (roles == null || !roles.Any())
        {
            logger.LogWarning("No Roles data found in the JSON file");
            return;
        }

        dbContext.Roles.AddRange(roles);
        dbContext.SaveChanges();

        logger.LogInformation("Successfully seeded {Count} roles", roles.Count);
    }


    private void SeedUsers()
    {
        if (dbContext.Users.Any())
        {
            logger.LogInformation("Users already seeded");
            return;
        }

        string usersFilePath = Path.Combine(_seedingDataPath, "Users.json");
        if (!File.Exists(usersFilePath))
        {
            logger.LogWarning("Users.json file not found at {FilePath}", usersFilePath);
            return;
        }

        string usersJson = File.ReadAllText(usersFilePath);
        List<UserData>? usersData = JsonSerializer.Deserialize<List<UserData>>(usersJson);

        if (usersData == null || !usersData.Any())
        {
            logger.LogWarning("No Users data found in the JSON file");
            return;
        }

        usersData.ForEach(u =>
        {
            var newUser = new User
            {
                Id = Guid.NewGuid(),
                Name = u.Name,
                City = u.City,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                UserName = u.Email,
                LastLoginDate = SystemClock.Now,
                RegistrationDate = SystemClock.Now,
                EmailConfirmed = true,
            };
            _ = userManager.CreateAsync(newUser, u.Password).Result;
            _ = userManager.AddToRoleAsync(newUser, u.Role).Result;
        });

        logger.LogInformation("Successfully seeded {Count} users", usersData.Count);
    }

    private sealed record UserData(
        string Name,
        string City,
        string Email,
        string PhoneNumber,
        string Password,
        string Role
    );
}
