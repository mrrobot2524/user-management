using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using UserManagement.Application.Auth;
using UserManagement.Application.Users;

namespace UserManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
        services.AddScoped<AuthService>();
        services.AddScoped<UserService>();
        return services;
    }
}