using Microsoft.EntityFrameworkCore;
using Store.Domain;

namespace Store.Application;

// What the use cases need from a database. Infrastructure decides how.
public interface IAppDbContext
{
    DbSet<Product> Products { get; }
    DbSet<Order> Orders { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
