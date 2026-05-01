using FluentValidation;

namespace CoolCycle_Backend.Application.Features.Identities.Users.Login;

public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{

    public LoginUserCommandValidator()
    {
        // Email is always required and must be a valid email address
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email must be a valid email address");
        
        // Password is always required
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}
