using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using CoolCycle_Backend.Application.Abstractions.Repositories;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Infrastructure.Database;

namespace CoolCycle_Backend.Infrastructure.Repositories;

public class UserCodeRepository(ApplicationDbContext dbContext)
    : RepositoryBase<UserCode>(dbContext), IUserCodeRepository
{
    public async Task<UserCode> CreateCodeAsync(
        Guid userId,
        string token,
        CodeUsageType usageType,
        TimeSpan expiresIn,
        CancellationToken cancellationToken = default)
    {
        var userCode = new UserCode
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = token,
            Code = GenerateRandomCode(),
            ExpiresIn = DateTime.UtcNow.Add(expiresIn),
            UsageType = usageType,
            CreatedOnUtc = DateTime.UtcNow
        };

        await AddAsync(userCode, cancellationToken);
        return userCode;
    }

    public async Task<UserCode?> GetByCodeAsync(Guid userId, string code, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefaultAsync(
            new UserCodeByCodeSpec(userId, code),
            cancellationToken
        );
    }

    public async Task<UserCode?> GetByTokenAsync(Guid userId, string token, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefaultAsync(
            new UserCodeByTokenSpec(userId, token),
            cancellationToken
        );
    }

    public void UpdateCode(UserCode userCode, CancellationToken cancellationToken = default)
    {
        // Mark entity as modified. EF Core will track changes automatically.
        dbContext.UserCodes.Update(userCode);
    }

    private static string GenerateRandomCode()
    {
        const string chars = "0123456789";
        var random = new Random();
        return new string(Enumerable.Range(0, 6)
            .Select(_ => chars[random.Next(chars.Length)])
            .ToArray());
    }
}

// Specifications for UserCode queries
public class UserCodeByCodeSpec : Specification<UserCode>
{
    public UserCodeByCodeSpec(Guid userId, string code)
    {
        Query
            .Where(uc => uc.UserId == userId && uc.Code == code)
            .OrderByDescending(uc => uc.CreatedOnUtc)
            .Take(1);
    }
}

public class UserCodeByTokenSpec : Specification<UserCode>
{
    public UserCodeByTokenSpec(Guid userId, string token)
    {
        Query
            .Where(uc => uc.UserId == userId && uc.Token == token)
            .OrderByDescending(uc => uc.CreatedOnUtc)
            .Take(1);
    }
}
