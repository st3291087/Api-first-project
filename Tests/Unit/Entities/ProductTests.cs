using Entity.Models;

namespace Tests.Unit.Entities;

public class ProductTests
{
    [Fact]
    public void NewProduct_HasAnEmptyOrderItemsCollection()
    {
        Product product = new();

        Assert.NotNull(product.OrderItems);
        Assert.Empty(product.OrderItems);
    }

    [Fact]
    public void Product_LinksToItsCategory()
    {
        Category category = new() { Id = 2, CategoryName = "Kitchen" };

        Product product = new() { Category = category, CategoryId = category.Id, Price = 19.9m };

        Assert.Same(category, product.Category);
        Assert.Equal(2, product.CategoryId);
        Assert.Equal(19.9m, product.Price);
    }
}
