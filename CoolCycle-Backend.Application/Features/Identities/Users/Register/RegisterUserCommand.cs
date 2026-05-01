using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Domain.Identity.Enum;

namespace CoolCycle_Backend.Application.Features.Identities.Users.Register;

public record RegisterUserCommand(
    string Name,
    string City,
    UnitType UnitType,
    string Email,
    string PhoneNumber,
    string Password
) : ICommand;
