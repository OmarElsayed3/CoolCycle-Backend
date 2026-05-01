using Ardalis.Specification;
using CoolCycle_Backend.Application.Features.Identities.Dtos;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Shared;

namespace CoolCycle_Backend.Application.Features.Identities.Specifications;

public class UserByFilterSpec : Specification<User>
{
    public UserByFilterSpec(UserFilter filter)
    {
        Query
            .AsNoTracking()
            //user is not admin
            .Where(u => u.EmailConfirmed == filter.IsEmailConfirmed, filter.IsEmailConfirmed is not null)
            .Where(u => u.LockoutEnd != null && u.LockoutEnd > SystemClock.Now, filter.IsLockout is not null)
            .Where(u => u.LockoutEnd != null && u.LockoutEnd > SystemClock.Now, filter.IsLockout is not null)
            .Search(u => u.Name, "%" + filter.Name + "%", !string.IsNullOrWhiteSpace(filter.Name))
            .Search(u => u.Email, "%" + filter.Email + "%", !string.IsNullOrWhiteSpace(filter.Email))
            .Search(u => u.PhoneNumber, "%" + filter.PhoneNumber + "%", !string.IsNullOrWhiteSpace(filter.PhoneNumber))
            .OrderBy(u => u.Name)
            .Skip(filter.PageSize * (filter.PageIndex - 1))
            .Take(filter.PageSize);
    }
}
