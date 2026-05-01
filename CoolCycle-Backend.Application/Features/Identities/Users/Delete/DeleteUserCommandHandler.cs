using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Application.Abstractions.Services;
using CoolCycle_Backend.Domain.Email;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Shared;
using Microsoft.AspNetCore.Identity;

namespace CoolCycle_Backend.Application.Features.Identities.Users.Delete;

public class DeleteUserCommandHandler(
    UserManager<User> userManager,
    IEmailService emailService
) : ICommandHandler<DeleteUserCommand, Guid>
{
    public async Task<Result<Guid>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var userToDelete = await userManager.FindByIdAsync(request.Id.ToString());

        if (userToDelete is null)
        {
            return Result.Failure<Guid>(Error.NotFound(IdentityMessageKeys.UserNotFound));
        }

        var roles = await userManager.GetRolesAsync(userToDelete);
        if (roles.Contains("Admin"))
        {
            return Result.Failure<Guid>(Error.Invalid(IdentityMessageKeys.AdminCannotBeDeleted));
        }

        var identityResult = await userManager.DeleteAsync(userToDelete);

        if (!identityResult.Succeeded)
        {
            var errors = string.Join(", ", identityResult.Errors.Select(e => e.Description));
            return Result.Failure<Guid>(Error.Failure(errors));
        }
        
        var mailModel = new AccountRejectedModel(userToDelete.Name, userToDelete.Email!);
        await emailService.SendEmailAsync(mailModel, EmailSubject.AccountRejected, HtmlTemplate.AccountRejected);
        
        return Result.Success(request.Id);
    }
}