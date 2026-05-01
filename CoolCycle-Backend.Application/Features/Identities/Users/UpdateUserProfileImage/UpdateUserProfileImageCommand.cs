using CoolCycle_Backend.Application.Abstractions.Messaging;
using Microsoft.AspNetCore.Http;

namespace CoolCycle_Backend.Application.Features.Identities.Users.UpdateUserProfileImage;

public record UpdateUserProfileImageCommand(IFormFile File) : ICommand;
