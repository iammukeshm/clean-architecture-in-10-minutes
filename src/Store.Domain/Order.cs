namespace Store.Domain;

public sealed class Order : Entity
{
    private const decimal DiscountThreshold = 100m;
    private const decimal DiscountRate = 0.10m;

    private readonly List<OrderItem> _items = [];

    public string CustomerEmail { get; private set; } = string.Empty;
    public IReadOnlyCollection<OrderItem> Items => _items;

    public decimal Subtotal => _items.Sum(i => i.LineTotal);
    public decimal Discount => Subtotal > DiscountThreshold ? Math.Round(Subtotal * DiscountRate, 2) : 0m;
    public decimal Total => Subtotal - Discount;

    private Order() { } // for EF Core

    public static Order Create(string customerEmail) => new() { CustomerEmail = customerEmail };

    public void AddItem(Product product, int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("Quantity must be at least 1.");
        }

        product.RemoveStock(quantity); // can't order more than we have
        _items.Add(new OrderItem(product, quantity));
    }
}
