using Entity.Models;

namespace Tests.Unit.Entities;

public class OrderTests
{
    [Fact]
    public void NewOrder_HasAnEmptyOrderItemsCollection()
    {
        Order order = new();

        Assert.NotNull(order.OrderItems);
        Assert.Empty(order.OrderItems);
    }

    [Fact]
    public void Order_LinksToItsUser()
    {
        User user = new() { Id = 5 };

        Order order = new() { User = user, UserId = user.Id };

        Assert.Same(user, order.User);
        Assert.Equal(5, order.UserId);
    }
}
