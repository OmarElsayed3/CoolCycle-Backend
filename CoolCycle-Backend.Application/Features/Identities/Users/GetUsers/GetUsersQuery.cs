using CoolCycle_Backend.Application.Abstractions.Messaging;
using CoolCycle_Backend.Application.Features.Identities.Dtos;
using CoolCycle_Backend.Domain.Shared;

namespace CoolCycle_Backend.Application.Features.Identities.Users.GetUsers;

public record GetUsersQuery(UserFilter Filter) : IQuery<PaginatedResponse<UserDto>>;
