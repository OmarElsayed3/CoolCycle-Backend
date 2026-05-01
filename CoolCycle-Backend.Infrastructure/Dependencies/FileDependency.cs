using CoolCycle_Backend.Application.Abstractions.Services;
using CoolCycle_Backend.Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CoolCycle_Backend.Infrastructure.Dependencies;

public static class FileDependency
{
    public static IServiceCollection AddFileServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(configuration.GetSection("Server").Get<ServerSetting>()!);
        services.AddScoped<IFileService, FileService>();

        return services;
    }
}
