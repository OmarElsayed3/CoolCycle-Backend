namespace CoolCycle_Backend.Application.Features.Identities.Dtos;

public record TokenResponseDto(
    string AccessToken,
    double ExpiresIn,
    string TokenType,
    string RefreshToken,
    int RefreshTokenExpiresIn
);
