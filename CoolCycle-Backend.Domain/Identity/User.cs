using CoolCycle_Backend.Domain.Identity.Enum;
using Microsoft.AspNetCore.Identity;

namespace CoolCycle_Backend.Domain.Identity;

public class User : IdentityUser<Guid>
{
    public string Name { get; set; } = null!;
    
    public string City { get; set; } = null!;

    public string? ProfileImage { get; set; }
    
    public UnitType UnitType { get; set; }

    public string? FcmToken { get; set; }

    public DateTime LastLoginDate { get; set; }

    public DateTime RegistrationDate { get; set; }
}