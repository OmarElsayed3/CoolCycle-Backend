using CoolCycle_Backend.Domain.Identity;

namespace CoolCycle_Backend.Application.Abstractions.Authentication;

public interface ITokenProvider
{
    (string acessToken, int expiresIn, string tokenType) CreateAccessToken(User user);

    (string refreshToken, int expiresIn) GenerateRefreshToken();
}