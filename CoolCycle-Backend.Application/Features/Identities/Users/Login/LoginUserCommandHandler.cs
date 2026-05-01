using CoolCycle_Backend.Application.Abstractions.Authentication;
using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Application.Features.Identities.Dtos;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Shared;
using Microsoft.AspNetCore.Identity;

namespace CoolCycle_Backend.Application.Features.Identities.Users.Login;

public class LoginUseCommandHandler(
    UserManager<User> userManager,
    ITokenProvider tokenProvider)
    : ICommandHandler<LoginUserCommand, TokenResponseDto>
{

    public async Task<Result<TokenResponseDto>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        User? user = await userManager.FindByEmailAsync(request.Email);

        // 1. Check if the user exists and if the password is correct
        if (user == null || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            return Result.Failure<TokenResponseDto>(Error.Invalid(IdentityMessageKeys.InvalidCredentials));
        }

        // 2. Check if the account has been approved by an admin (EmailConfirmed is used as the approval flag)
        if (!user.EmailConfirmed)
        {
            return Result.Failure<TokenResponseDto>(Error.Invalid(IdentityMessageKeys.AccountPendingApproval));
        }

        // 3. Generate access token and refresh token
        (string accessToken, int expiresIn, string tokenType) =
            tokenProvider.CreateAccessToken(user);
        
        (string refreshToken, int refreshTokenExpiresIn) =
            tokenProvider.GenerateRefreshToken();
        
        // 4. Update the user's last login date
        await SetUserLastLoginDate(user);

        return Result.Success(new TokenResponseDto(
            accessToken, 
            expiresIn,
            tokenType, 
            refreshToken,
            refreshTokenExpiresIn
            ));
    }
    

    private static Result<TokenResponseDto> HandleSignInResult(SignInResult result)
    {
        if (result.IsLockedOut)
        {
            return Result.Failure<TokenResponseDto>(Error.Invalid(IdentityMessageKeys.LockoutEnabled));
        }

        if (result.IsNotAllowed)
        {
            return Result.Failure<TokenResponseDto>(Error.Invalid(IdentityMessageKeys.EmailNotConfirmed));
        }

        return Result.Failure<TokenResponseDto>(Error.Invalid(IdentityMessageKeys.SignInError));
    }

    private async Task SetUserLastLoginDate(User user)
    {
        user.LastLoginDate = SystemClock.Now;
        await userManager.UpdateAsync(user);
    }
}
