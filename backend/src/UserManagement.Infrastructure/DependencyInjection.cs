using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserManagement.Application.Abstractions;
using UserManagement.Infrastructure.Email;
using UserManagement.Infrastructure.Persistence;
using UserManagement.Infrastructure.Security;

namespace UserManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options
            .UseNpgsql(configuration.GetConnectionString("Database"))
            .UseSnakeCaseNamingConvention());
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddDataProtection()
            .SetApplicationName("UserManagement")
            .PersistKeysToDbContext<AppDbContext>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        services.AddEmail(configuration);
        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }

    private static void AddEmail(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(EmailOptions.SectionName);
        services.AddOptions<EmailOptions>()
            .Bind(section)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<ConfirmationEmailQueue>();
        services.AddSingleton<IConfirmationEmailQueue>(provider =>
            provider.GetRequiredService<ConfirmationEmailQueue>());
        services.AddHostedService<ConfirmationEmailWorker>();

        services.AddHttpClient();
        if (section.GetValue<EmailProvider>(nameof(EmailOptions.Provider)) == EmailProvider.Brevo)
        {
            services.AddSingleton<IEmailSender, BrevoEmailSender>();
        }
        else
        {
            services.AddSingleton<IEmailSender, SmtpEmailSender>();
        }
    }
}