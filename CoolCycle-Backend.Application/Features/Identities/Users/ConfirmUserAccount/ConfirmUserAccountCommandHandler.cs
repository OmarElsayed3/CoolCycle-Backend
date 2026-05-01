using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Application.Abstractions.Services;
using CoolCycle_Backend.Domain.Email;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Shared;
using Microsoft.AspNetCore.Identity;

namespace CoolCycle_Backend.Application.Features.Identities.Users.ConfirmUserAccount;

public class ConfirmUserAccountCommandHandler(UserManager<User> userManager, IEmailService emailService)
    : ICommandHandler<ConfirmUserAccountCommand>
{
    public async Task<Result> Handle(ConfirmUserAccountCommand request, CancellationToken cancellationToken)
    {
        User? user = await userManager.FindByIdAsync(request.UserId.ToString());

        if (user is null)
        {
            return Result.Failure(Error.NotFound(IdentityMessageKeys.UserNotFound));
        }

        if (user.EmailConfirmed)
        {
            return Result.Failure(Error.Conflict(IdentityMessageKeys.AccountAlreadyApproved));
        }

        // Use the UserManager token pipeline to confirm the email (approval flag)
        string token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        IdentityResult result = await userManager.ConfirmEmailAsync(user, token);

        if (!result.Succeeded)
        {
            IEnumerable<Error> errors = result.Errors
                .Select(e => new Error(e.Code, ErrorType.Validation));
            return Result.Failure(new ValidationError([.. errors]));
        }

        var mailModel = new AccountApprovedModel(user.Name, user.Email!);
        await emailService.SendEmailAsync(mailModel, EmailSubject.AccountApproved, HtmlTemplate.AccountApproved);

        return Result.Success();
    }
}
