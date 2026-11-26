namespace Store.Domain.Tests;

public class OrderTests
{
    [Fact]
    public void Orders_above_100_get_10_percent_off()
    {
        var keyboard = Product.Create("Mechanical Keyboard", 80m, stock: 10);
        var order = Order.Create("jane@example.com");

        order.AddItem(keyboard, 2); // 160

        Assert.Equal(16m, order.Discount);
        Assert.Equal(144m, order.Total);
    }

    [Fact]
    public void Orders_of_exactly_100_get_no_discount()
    {
        var cable = Product.Create("USB-C Cable", 20m, stock: 10);
        var order = Order.Create("jane@example.com");

        order.AddItem(cable, 5); // 100

        Assert.Equal(0m, order.Discount);
        Assert.Equal(100m, order.Total);
    }

    [Fact]
    public void Cannot_order_more_than_in_stock()
    {
        var monitor = Product.Create("27-inch Monitor", 250m, stock: 3);
        var order = Order.Create("jane@example.com");

        Assert.Throws<DomainException>(() => order.AddItem(monitor, 4));
    }

    [Fact]
    public void Adding_an_item_reduces_stock()
    {
        var monitor = Product.Create("27-inch Monitor", 250m, stock: 3);
        var order = Order.Create("jane@example.com");

        order.AddItem(monitor, 2);

        Assert.Equal(1, monitor.Stock);
    }
}
