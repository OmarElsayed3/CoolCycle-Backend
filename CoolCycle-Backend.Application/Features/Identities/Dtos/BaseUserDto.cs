namespace CoolCycle_Backend.Application.Features.Identities.Dtos;

public record BaseUserDto(
    Guid Id,
    string Name,
    string Email,
    bool IsActive,
    string PhoneNumber,
    string? ProfileImage);