using Entity.Models;
using Repository;
using Tests.Helpers;

namespace Tests.Integration.Repositories;

[Trait("Category", "Integration")]
public class ProductRepositoryIntegrationTests : IntegrationTestBase
{
    private readonly ProductRepository _repository;
    private readonly Category _kitchen = TestData.Category("Kitchen");
    private readonly Category _childrenRoom = TestData.Category("ChildrenRoom");

    public ProductRepositoryIntegrationTests(LocalDbFixture fixture) : base(fixture)
    {
        _repository = new ProductRepository(Context);
    }

    private Task SeedProductsAsync() => SeedAsync(
        TestData.Product(_kitchen, "Table", 300m, "Big oak table"),
        TestData.Product(_kitchen, "Chair", 99.90m, "Wooden chair"),
        TestData.Product(_childrenRoom, "Bed", 500m, "Small wooden bed"));

    private static string[] Names(IEnumerable<Product> products) => products.Select(p => p.ProductName).ToArray();

    [Fact]
    public async Task Get_WithoutFilters_ReturnsAllOrderedByPriceWithCategory()
    {
        await SeedProductsAsync();

        IEnumerable<Product> products = await _repository.Get(null, null, null, null, []);

        Assert.Equal(["Chair", "Table", "Bed"], Names(products));
        Assert.All(products, p => Assert.NotNull(p.Category));
    }

    [Fact]
    public async Task Get_TextFilters_AreCaseInsensitiveInSqlServer()
    {
        await SeedProductsAsync();

        Assert.Equal(["Chair", "Bed"], Names(await _repository.Get(null, "WOODEN", null, null, [])));
        Assert.Equal(["Table"], Names(await _repository.Get("table", null, null, null, [])));
    }

    [Fact]
    public async Task Get_PriceRange_KeepsMoneyPrecision()
    {
        await SeedProductsAsync();

        Product chair = Assert.Single(await _repository.Get(null, null, null, 100, []));

        Assert.Equal(99.90m, chair.Price);
    }

    [Fact]
    public async Task Get_ByCategoryIds_TranslatesToSqlIn()
    {
        await SeedProductsAsync();

        IEnumerable<Product> products = await _repository.Get(null, null, null, null, [_kitchen.Id]);

        Assert.Equal(["Chair", "Table"], Names(products));
    }

    [Fact]
    public async Task Get_WithNoMatch_ReturnsEmpty()
    {
        await SeedProductsAsync();

        Assert.Empty(await _repository.Get(null, null, 1000, null, []));
    }
}
