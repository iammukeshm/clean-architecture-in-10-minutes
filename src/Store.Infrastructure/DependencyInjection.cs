using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SendGrid;
using Store.Application;
using Store.Infrastructure.Email;
using Store.Infrastructure.Persistence;

namespace Store.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Aspire registers AppDbContext in the API project. Here we only plug
        // the real implementations into the Application layer's interfaces.
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        // No SendGrid key configured: log emails instead of sending them.
        var section = configuration.GetSection(SendGridOptions.Section);
        var sendGrid = new SendGridOptions
        {
            ApiKey = section[nameof(SendGridOptions.ApiKey)] ?? string.Empty,
            FromEmail = section[nameof(SendGridOptions.FromEmail)] ?? string.Empty,
            FromName = section[nameof(SendGridOptions.FromName)] ?? "Store",
        };
        if (string.IsNullOrWhiteSpace(sendGrid.ApiKey))
        {
            services.AddScoped<IEmailSender, FakeEmailSender>();
            return services;
        }

        services.AddSingleton(sendGrid);
        services.AddSingleton<ISendGridClient>(new SendGridClient(sendGrid.ApiKey));
        services.AddScoped<IEmailSender, SendGridEmailSender>();
        return services;
    }
}
