using CoolCycle_Backend.Application.Abstractions.Messaging;

namespace CoolCycle_Backend.Application.Features.Identities.Users.ConfirmUserAccount;

public record ConfirmUserAccountCommand(Guid UserId) : ICommand;
