namespace CoolCycle_Backend.Application.Features.Identities.Dtos;

public record UserDto(
    Guid Id,
    string Name,
    string City,
    string Email,
    bool EmailConfirmed,
    string PhoneNumber,
    string? ProfileImageUrl,
    bool IsLockoutEnabled,
    DateTimeOffset? LockoutEnd,
    DateTime RegistrationDate,
    DateTime LastLoginAt,
    IList<string> Roles
);
