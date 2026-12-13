using Entity.Models;

namespace Tests.Unit.Entities;

public class OrderItemTests
{
    [Fact]
    public void NewOrderItem_HasNoProductOrderOrQuantity()
    {
        OrderItem item = new();

        Assert.Null(item.ProductId);
        Assert.Null(item.OrderId);
        Assert.Null(item.Ouantity);
    }

    [Fact]
    public void OrderItem_StoresItsProperties()
    {
        OrderItem item = new() { OrderItemId = 1, ProductId = 3, OrderId = 2, Ouantity = 4 };

        Assert.Equal(1, item.OrderItemId);
        Assert.Equal(3, item.ProductId);
        Assert.Equal(2, item.OrderId);
        Assert.Equal(4.0, item.Ouantity);
    }
}
