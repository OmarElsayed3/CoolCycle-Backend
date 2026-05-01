using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Application.Abstractions.Repositories;
using CoolCycle_Backend.Application.Abstractions.Services;
using CoolCycle_Backend.Application.Features.Identities.Dtos;
using CoolCycle_Backend.Application.Features.Identities.Specifications;
using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Shared;
using Microsoft.AspNetCore.Identity;

namespace CoolCycle_Backend.Application.Features.Identities.Users.GetUsers;

public class GetUsersQueryHandler(
    IReadRepository<User> userRepository,
    UserManager<User> userManager,
    IFileService fileService)
    : IQueryHandler<GetUsersQuery, PaginatedResponse<UserDto>>
{
    public async Task<Result<PaginatedResponse<UserDto>>> Handle(GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        List<User> users = await userRepository.ListAsync(new UserByFilterSpec(request.Filter), cancellationToken);

        int totalCount = await userRepository.CountAsync(new UserByFilterSpec(request.Filter), cancellationToken);

        var userDtos = users
            .Where(u => !userManager.IsInRoleAsync(u, "Admin").Result)
            .Select(u => new UserDto(u.Id,
            u.Name,
            u.City,
            u.Email!,
            u.EmailConfirmed,
            u.PhoneNumber ?? string.Empty,
            fileService.GetFileUrl(u.ProfileImage),
            u.LockoutEnabled,
            u.LockoutEnd,
            u.RegistrationDate,
            u.LastLoginDate,
            userManager.GetRolesAsync(u).Result
        )).ToList();


        var paginatedResponse = new PaginatedResponse<UserDto>(
            userDtos,
            totalCount,
            request.Filter.PageIndex,
            request.Filter.PageSize
        );

        return Result.Success(paginatedResponse);
    }
}
