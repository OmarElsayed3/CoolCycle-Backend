using CoolCycle_Backend.Domain.Identity;

namespace CoolCycle_Backend.Application.Abstractions.Repositories;

public interface IUserCodeRepository
{
    Task<UserCode> CreateCodeAsync(
        Guid userId,
        string token,
        CodeUsageType usageType,
        TimeSpan expiresIn,
        CancellationToken cancellationToken = default);
    Task<UserCode?> GetByCodeAsync(Guid userId, string code, CancellationToken cancellationToken = default);
    Task<UserCode?> GetByTokenAsync(Guid userId, string token, CancellationToken cancellationToken = default);
    void UpdateCode(UserCode userCode, CancellationToken cancellationToken = default);
}
