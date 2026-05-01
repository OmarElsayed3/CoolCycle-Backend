using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Application.Features.Identities.Dtos;

namespace CoolCycle_Backend.Application.Features.Identities.Users.Login;

public record LoginUserCommand(
    string Email,
    string Password
) : ICommand<TokenResponseDto>;
