using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Store.Domain;

namespace Store.Infrastructure.Persistence;

// DEMO ONLY. Applies migrations and seeds products on startup so the sample runs
// with one command. In production, apply migrations from your deployment pipeline.
public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        await context.Database.MigrateAsync(cancellationToken);

        if (await context.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        context.Products.AddRange(
            Product.Create("Mechanical Keyboard", 80m, 10),
            Product.Create("USB-C Cable", 15m, 50),
            Product.Create("27-inch Monitor", 250m, 3));

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded sample products.");
    }
}
