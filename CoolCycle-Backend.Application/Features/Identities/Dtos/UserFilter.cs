using CoolCycle_Backend.Domain.Shared;

namespace CoolCycle_Backend.Application.Features.Identities.Dtos;

public sealed record UserFilter : BaseFilter
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public bool? IsLockout { get; set; }
    public bool? IsEmailConfirmed { get; set; }
}
