using CoolCycle_Backend.Application.Abstractions.Messaging;

namespace CoolCycle_Backend.Application.Features.Identities.Users.Delete;

public record DeleteUserCommand(Guid Id) : ICommand<Guid>;