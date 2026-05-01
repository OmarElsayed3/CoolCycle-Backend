using CoolCycle_Backend.Application.Abstractions.Authentication;
using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Shared;
using Microsoft.AspNetCore.Identity;

namespace CoolCycle_Backend.Application.Features.Identities.Users.ChangePassword;

public class ChangePasswordCommandHandler(UserManager<User> userManager, IUserContext userContext)
    : ICommandHandler<ChangePasswordCommand>
{
    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        User? user = await userManager.FindByEmailAsync(request.Email);

        if (user is null || !user.Id.Equals(userContext.GetUserId()))
        {
            return Result.Failure(Error.NotFound(IdentityMessageKeys.UserNotFound));
        }

        IdentityResult identityResult =
            await userManager.ChangePasswordAsync(user, request.OldPassword, request.NewPassword);

        if (identityResult.Succeeded)
        {
            return Result.Success();
        }

        IEnumerable<Error> errors = identityResult.Errors
            .Select(e => new Error(e.Code, ErrorType.Validation));

        return Result.Failure(new ValidationError([.. errors]));
    }
}
