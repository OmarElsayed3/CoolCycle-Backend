using Microsoft.AspNetCore.Identity;

namespace CoolCycle_Backend.Domain.Identity;

public class Role : IdentityRole<Guid>
{
    public string? Description { get; set; }

    // EF Core requires a parameterless constructor for the entity type
    public Role()
    {
    }

    public Role(string name, string? description)
    {
        Name = name;
        Description = description;
    }
}