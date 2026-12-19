using JobFlow.Application.Interfaces.IService;
using JobFlow.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace JobFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}