using Store.Application.Orders;

namespace Store.Api.Endpoints;

public static class OrderEndpoints
{
    public static void MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        // Receive the request, hand it to the use case, return the response. That's all.
        app.MapPost("/orders", async (PlaceOrderCommand command, PlaceOrderHandler handler, CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(command, ct);
            return Results.Created($"/orders/{result.OrderId}", result);
        });
    }
}
