using CoolCycle_Backend.Application.Abstractions.Messaging;

namespace CoolCycle_Backend.Application.Features.Identities.Users.ChangePassword;

public record ChangePasswordCommand(string Email, string OldPassword, string NewPassword) : ICommand;
