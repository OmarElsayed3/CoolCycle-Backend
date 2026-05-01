using CoolCycle_Backend.Application.Abstractions.Messaging;

namespace CoolCycle_Backend.Application.Features.Identities.Users.ResetPassword;

public record ResetPasswordCommand(string Email) : ICommand;
