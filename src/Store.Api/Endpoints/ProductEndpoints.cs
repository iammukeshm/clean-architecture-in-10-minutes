using Microsoft.EntityFrameworkCore;
using Store.Application;

namespace Store.Api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        // Lists the seeded products so you can copy an id into POST /orders.
        app.MapGet("/products", async (IAppDbContext db, CancellationToken ct) =>
            await db.Products.AsNoTracking().ToListAsync(ct));
    }
}
