using Entity.Models;

namespace Tests.Helpers;

/// <summary>Builders for valid entities, so each test states only the values it cares about.</summary>
public static class TestData
{
    public static User User(string email = "user@test.com", string password = "Pa$$w0rd-Strong!") => new()
    {
        FirstName = "Test",
        LastName = "User",
        Email = email,
        Password = password
    };

    public static Category Category(string name = "Kitchen") => new() { CategoryName = name };

    public static Product Product(Category category, string name = "Chair", decimal price = 100m, string description = "Wooden chair") => new()
    {
        ProductName = name,
        Price = price,
        Description = description,
        ImageName = $"{name}.png",
        Category = category
    };

    public static Order Order(User user, params (Product Product, double Quantity)[] items)
    {
        Order order = new() { OrderDate = new DateTime(2026, 12, 1, 10, 0, 0), OrderSum = 50, User = user };
        foreach ((Product product, double quantity) in items)
            order.OrderItems.Add(new OrderItem { Product = product, Ouantity = quantity });
        return order;
    }
}
