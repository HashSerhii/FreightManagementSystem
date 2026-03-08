using FreightManagement.Application.Interfaces;
using FreightManagement.Application.Mediator.Interfaces;
using FreightManagement.Application.Services; 
using Microsoft.Extensions.DependencyInjection;

namespace FreightManagement.Application;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMediator, Mediator.Mediator>();
        
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}