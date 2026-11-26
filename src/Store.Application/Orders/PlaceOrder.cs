namespace Store.Application.Orders;

public sealed record PlaceOrderCommand(string CustomerEmail, List<OrderLine> Items);

public sealed record OrderLine(Guid ProductId, int Quantity);

public sealed record PlaceOrderResult(Guid OrderId, decimal Subtotal, decimal Discount, decimal Total);
