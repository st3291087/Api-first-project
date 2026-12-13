using Entity.Models;

namespace Tests.Unit.Entities;

public class CategoryTests
{
    [Fact]
    public void NewCategory_HasAnEmptyProductsCollection()
    {
        Category category = new();

        Assert.NotNull(category.Products);
        Assert.Empty(category.Products);
    }

    [Fact]
    public void Category_StoresItsName()
    {
        Category category = new() { Id = 1, CategoryName = "Kitchen" };

        Assert.Equal((1, "Kitchen"), (category.Id, category.CategoryName));
    }
}
