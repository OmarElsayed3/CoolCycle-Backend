using CoolCycle_Backend.Application.Abstractions.Repositories;
using CoolCycle_Backend.Application.Abstractions.Services;
using CoolCycle_Backend.Infrastructure.Repositories;
using CoolCycle_Backend.Infrastructure.Services;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace CoolCycle_Backend.Infrastructure.Dependencies;

public static class RepositoryDependency
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped(typeof(IReadRepository<>), typeof(ReadRepository<>));
        
        services.AddScoped<IUrlService, UrlService>();
        services.AddScoped<IUserCodeRepository, UserCodeRepository>();

        return services;
    }
}
