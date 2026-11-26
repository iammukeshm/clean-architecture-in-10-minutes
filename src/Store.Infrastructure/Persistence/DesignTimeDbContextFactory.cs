using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Store.Infrastructure.Persistence;

// Used only by the EF Core CLI (dotnet ef) so you can add migrations without
// starting Aspire. At runtime, Aspire supplies the real connection string.
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=storedb;Username=postgres;Password=postgres")
            .Options;

        return new AppDbContext(options);
    }
}
