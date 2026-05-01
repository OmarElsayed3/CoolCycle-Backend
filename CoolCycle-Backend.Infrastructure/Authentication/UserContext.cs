using CoolCycle_Backend.Application.Abstractions.Authentication;
using Microsoft.AspNetCore.Http;

namespace CoolCycle_Backend.Infrastructure.Authentication;

public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    public Guid GetUserId()
    {
        string userId = httpContextAccessor
            .HttpContext?
            .User
            .GetUserId() ?? throw new ApplicationException("User context is unavailable");

        return Guid.Parse(userId);
    }
}