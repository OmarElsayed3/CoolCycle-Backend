using CoolCycle_Backend.Application.Abstractions.Messaging;

namespace CoolCycle_Backend.Application.Features.Identities.Users.ResetPasswordConfirm;

public record ResetPasswordConfirmCommand(string Email, string Code, string Password) : ICommand;
