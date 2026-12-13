using Entity.Models;
using Repository;
using Tests.Helpers;

namespace Tests.Unit.Repositories;

public class ProductRepositoryTests : IDisposable
{
    private readonly Project_APIContext _context = InMemoryContextFactory.Create();
    private readonly ProductRepository _repository;
    private readonly Category _kitchen = TestData.Category("Kitchen");
    private readonly Category _childrenRoom = TestData.Category("ChildrenRoom");

    public ProductRepositoryTests()
    {
        _repository = new ProductRepository(_context);
        _context.Products.AddRange(
            TestData.Product(_kitchen, "Table", 300m, "Big oak table"),
            TestData.Product(_kitchen, "Chair", 100m, "Wooden chair"),
            TestData.Product(_childrenRoom, "Bed", 500m, "Small wooden bed"));
        _context.SaveChanges();
    }

    public void Dispose() => _context.Dispose();

    private static string[] Names(IEnumerable<Product> products) => products.Select(p => p.ProductName).ToArray();

    [Fact]
    public async Task Get_WithoutFilters_ReturnsAllProductsOrderedByPrice()
    {
        IEnumerable<Product> products = await _repository.Get(null, null, null, null, []);

        Assert.Equal(["Chair", "Table", "Bed"], Names(products));
    }

    [Fact]
    public async Task Get_IncludesTheCategory()
    {
        IEnumerable<Product> products = await _repository.Get("Bed", null, null, null, []);

        Assert.Equal("ChildrenRoom", Assert.Single(products).Category.CategoryName);
    }

    [Fact]
    public async Task Get_ByName_ReturnsProductsWhoseNameContainsIt()
    {
        Assert.Equal(["Table"], Names(await _repository.Get("Tab", null, null, null, [])));
    }

    [Fact]
    public async Task Get_ByDescription_ReturnsProductsWhoseDescriptionContainsIt()
    {
        Assert.Equal(["Chair", "Bed"], Names(await _repository.Get(null, "ood", null, null, [])));
    }

    [Fact]
    public async Task Get_ByPriceRange_ReturnsProductsInsideTheRange()
    {
        Assert.Equal(["Table"], Names(await _repository.Get(null, null, 200, 400, [])));
    }

    [Fact]
    public async Task Get_ByMinPriceOnly_ExcludesCheaperProducts()
    {
        Assert.Equal(["Table", "Bed"], Names(await _repository.Get(null, null, 300, null, [])));
    }

    [Fact]
    public async Task Get_ByCategoryIds_ReturnsOnlyThoseCategories()
    {
        IEnumerable<Product> products = await _repository.Get(null, null, null, null, [_childrenRoom.Id]);

        Assert.Equal(["Bed"], Names(products));
    }

    [Fact]
    public async Task Get_WithNoMatch_ReturnsEmpty()
    {
        Assert.Empty(await _repository.Get("no-such-product", null, null, null, []));
    }
}
