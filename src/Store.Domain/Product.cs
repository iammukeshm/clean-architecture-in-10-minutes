namespace Store.Domain;

public sealed class Product : Entity
{
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    private Product() { } // for EF Core

    public static Product Create(string name, decimal price, int stock) =>
        new() { Name = name, Price = price, Stock = stock };

    internal void RemoveStock(int quantity)
    {
        if (quantity > Stock)
        {
            throw new DomainException($"Only {Stock} of '{Name}' left in stock.");
        }

        Stock -= quantity;
    }
}
