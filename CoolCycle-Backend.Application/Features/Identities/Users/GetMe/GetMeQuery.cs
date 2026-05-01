using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Application.Features.Identities.Dtos;

namespace CoolCycle_Backend.Application.Features.Identities.Users.GetMe;

public record GetMeQuery : IQuery<UserDto>;