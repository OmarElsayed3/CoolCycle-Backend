using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Identity.Event;
using CoolCycle_Backend.Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;
using ValidationError = CoolCycle_Backend.Domain.Shared.ValidationError;

namespace CoolCycle_Backend.Application.Features.Identities.Users.Register;

public class RegisterUserCommandHandler(UserManager<User> userManager, IMediator mediator)
    : ICommandHandler<RegisterUserCommand>
{
    public async Task<Result> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var existingUserWithEmail = userManager.Users.FirstOrDefault(u => u.Email == request.Email);
        var existingUserWithPhone = userManager.Users.FirstOrDefault(u => u.PhoneNumber == request.PhoneNumber);
        if (existingUserWithEmail != null)
        {
            return Result.Failure(new ValidationError([
                Error.Conflict("Email is already registered")
            ]));
        }
        if (existingUserWithPhone != null)
        {
            return Result.Failure(new ValidationError([
                Error.Conflict("Phone number is already registered")
            ]));
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Name = request.Name,
            City =  request.City,
            UnitType = request.UnitType,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            RegistrationDate = SystemClock.Now,
            EmailConfirmed = false, // Requires admin approval before user can log in
        };

        IdentityResult result = await userManager.CreateAsync(user, request.Password);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "User");

            await mediator.Publish(new UserRegisteredDomainEvent(user), cancellationToken);

            return Result.Success();
        }

        IEnumerable<Error> errors = result.Errors
            .Select(e => new Error(e.Code, ErrorType.Validation));

        return Result.Failure(new ValidationError([.. errors]));
    }
}
