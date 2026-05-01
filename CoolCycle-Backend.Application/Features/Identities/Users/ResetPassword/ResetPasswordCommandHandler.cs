using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Application.Abstractions.Repositories;
using CoolCycle_Backend.Application.Abstractions.Services;
using CoolCycle_Backend.Domain.Email;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CoolCycle_Backend.Application.Features.Identities.Users.ResetPassword;

public class ResetPasswordCommandHandler(
    UserManager<User> userManager,
    IEmailService emailService,
    IUserCodeRepository userCodeRepository,
    IOptions<DataProtectionTokenProviderOptions> tokenOptions)
    : ICommandHandler<ResetPasswordCommand>
{
    public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        User? user = await userManager.FindByEmailAsync(request.Email);

        if (user is null)
        {
            return Result.Failure(error: Error.NotFound(IdentityMessageKeys.UserNotFound));
        }

        if (!user.EmailConfirmed)
        {
            return Result.Failure(Error.Invalid(IdentityMessageKeys.AccountPendingApproval));
        }

        string token = await userManager.GeneratePasswordResetTokenAsync(user);
        TimeSpan tokenLifetime = tokenOptions.Value.TokenLifespan;

        UserCode userCode = await userCodeRepository.CreateCodeAsync(
            user.Id,
            token,
            CodeUsageType.Code,
            tokenLifetime,
            cancellationToken);

        var mailModel = new ResetPasswordModel(user.Name, user.Email!, userCode.Code)
        {
            ExpiredInMinutes = (int)tokenLifetime.TotalMinutes
        };

        await emailService.SendEmailAsync(mailModel, EmailSubject.PasswordReset, HtmlTemplate.ResetPassword);

        return Result.Success();
    }
}
