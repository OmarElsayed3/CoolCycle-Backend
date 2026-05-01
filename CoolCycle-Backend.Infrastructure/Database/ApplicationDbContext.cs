using CoolCycle_Backend.Domain.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CoolCycle_Backend.Infrastructure.Database;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
    :IdentityDbContext <User, Role, Guid>(options)
{
    public DbSet<UserCode> UserCodes { get; set; }
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
    }
}