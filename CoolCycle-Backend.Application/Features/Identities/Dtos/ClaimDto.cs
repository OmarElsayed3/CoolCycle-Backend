namespace CoolCycle_Backend.Application.Features.Identities.Dtos;

public record ClaimDto(Guid Id, string Type, string Value, string? Description);
