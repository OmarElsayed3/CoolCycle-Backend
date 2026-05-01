using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Application.Abstractions.Repositories;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Shared;
using Microsoft.AspNetCore.Identity;

namespace CoolCycle_Backend.Application.Features.Identities.Users.ResetPasswordConfirm;

public class ResetPasswordConfirmCommandHandler(
    UserManager<User> userManager,
    IUserCodeRepository userCodeRepository)
    : ICommandHandler<ResetPasswordConfirmCommand>
{
    public async Task<Result> Handle(ResetPasswordConfirmCommand request, CancellationToken cancellationToken)
    {
        User? user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return Result.Failure(Error.NotFound(IdentityMessageKeys.UserNotFound));
        }

        UserCode? userCode = await userCodeRepository.GetByCodeAsync(user.Id, request.Code, cancellationToken);
        if (userCode is null || userCode.UsageType != CodeUsageType.Code)
        {
            return Result.Failure(Error.Invalid(IdentityMessageKeys.InvalidConfirmationCode));
        }

        if (userCode.ExpiresIn <= DateTime.UtcNow)
        {
            return Result.Failure(Error.Invalid(IdentityMessageKeys.InvalidConfirmationCode));
        }

        IdentityResult identityResult = await userManager.ResetPasswordAsync(user, userCode.Token, request.Password);
        if (identityResult.Succeeded)
        {
            userCode.Code = string.Empty;
            userCode.Token = string.Empty;
            userCode.ExpiresIn = DateTime.UtcNow.AddMinutes(-1);
            userCodeRepository.UpdateCode(userCode, cancellationToken);
            return Result.Success();
        }

        IEnumerable<Error> errors = identityResult.Errors
            .Select(e => new Error(e.Code, ErrorType.Validation));

        return Result.Failure(new ValidationError([.. errors]));
    }
}
