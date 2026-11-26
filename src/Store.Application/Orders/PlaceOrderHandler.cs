using Microsoft.EntityFrameworkCore;
using Store.Domain;

namespace Store.Application.Orders;

public sealed class PlaceOrderHandler(IAppDbContext db, IEmailSender emailSender)
{
    public async Task<PlaceOrderResult> HandleAsync(PlaceOrderCommand command, CancellationToken cancellationToken)
    {
        // 1. Load the products
        var ids = command.Items.Select(i => i.ProductId).ToList();
        var products = await db.Products
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        // 2. Create the order. The domain applies the stock and discount rules.
        var order = Order.Create(command.CustomerEmail);
        foreach (var line in command.Items)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
            {
                throw new DomainException($"Product {line.ProductId} does not exist.");
            }

            order.AddItem(product, line.Quantity);
        }

        // 3. Save it
        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);

        // 4. Send the confirmation
        await emailSender.SendAsync(order.CustomerEmail, "Order confirmed",
            $"Thanks! Your total is {order.Total:C}.", cancellationToken);

        return new PlaceOrderResult(order.Id, order.Subtotal, order.Discount, order.Total);
    }
}
