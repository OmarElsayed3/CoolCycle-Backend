namespace CoolCycle_Backend.Application.Features.Identities.Dtos;

public record GetAllClaimsDto(string Type, List<ClaimDto> Claims);
