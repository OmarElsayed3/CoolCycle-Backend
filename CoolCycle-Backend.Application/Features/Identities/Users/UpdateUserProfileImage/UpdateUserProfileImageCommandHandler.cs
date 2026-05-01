using CoolCycle_Backend.Application.Abstractions.Authentication;
using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Application.Abstractions.Services;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Shared;
using Microsoft.AspNetCore.Identity;

namespace CoolCycle_Backend.Application.Features.Identities.Users.UpdateUserProfileImage;

public class UpdateUserProfileImageCommandHandler(
    UserManager<User> userManager,
    IUserContext userContext,
    IFileService fileService)
    : ICommandHandler<UpdateUserProfileImageCommand>
{
    public async Task<Result> Handle(UpdateUserProfileImageCommand request, CancellationToken cancellationToken)
    {
        if (request.File is null || request.File.Length == 0)
        {
            return Result.Failure(Error.Invalid("ProfileImageRequired"));
        }

        User? user = userManager.Users.FirstOrDefault(u => u.Id.Equals(userContext.GetUserId()));

        if (user is null)
        {
            return Result.Failure(Error.NotFound(IdentityMessageKeys.UserNotFound));
        }

        if (!string.IsNullOrWhiteSpace(user.ProfileImage))
        {
            await fileService.DeleteFileAsync(user.ProfileImage, cancellationToken);
        }

        await using Stream fileStream = request.File.OpenReadStream();
        string storedPath = await fileService.UploadFileAsync(fileStream, request.File.FileName, cancellationToken);
        string resolvedUrl = fileService.GetFileUrl(storedPath) ?? storedPath;

        user.ProfileImage = resolvedUrl;

        await userManager.UpdateAsync(user);

        return Result.Success();
    }
}
