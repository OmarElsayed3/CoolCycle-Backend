namespace CoolCycle_Backend.Application.Abstractions.Services;

public interface IUrlService
{
    string GetGoogleLoginCallbackUrl(string? returnUrl);
} 