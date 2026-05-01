using AutoMapper;
using CoolCycle_Backend.Application.Features.Identities.Dtos;

namespace CoolCycle_Backend.Application.Mapping.User;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<Domain.Identity.User, BaseUserDto>();
    }
}