using CoolCycle_Backend.Application.Abstractions.Authentication;
using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Application.Abstractions.Services;
using CoolCycle_Backend.Application.Features.Identities.Dtos;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Shared;
using Microsoft.AspNetCore.Identity;

namespace CoolCycle_Backend.Application.Features.Identities.Users.GetMe;

public class GetMeQueryHandler(
    UserManager<User> userManager, 
    IUserContext userContext,
    IFileService fileService)
    : IQueryHandler<GetMeQuery, UserDto>
{
    public async Task<Result<UserDto>> Handle(GetMeQuery request, CancellationToken cancellationToken)
    {
        User? user = userManager.Users.FirstOrDefault(u => u.Id.Equals(userContext.GetUserId()));
        if (user is null)
        {
            return Result.Failure<UserDto>(Error.NotFound(IdentityMessageKeys.UserNotFound));
        }
        
        var userDto = new UserDto(
            user.Id,
            user.Name,
            user.City,
            user.Email ?? string.Empty,
            user.EmailConfirmed,
            user.PhoneNumber ?? string.Empty,
            fileService.GetFileUrl(user.ProfileImage),
            user.LockoutEnabled,
            user.LockoutEnd,
            user.RegistrationDate,
            user.LastLoginDate,
            await userManager.GetRolesAsync(user));
        
        return Result.Success(userDto);
    }
}