using Entity.Models;
using Moq;
using Repository;
using Service;
using Tests.Helpers;

namespace Tests.Unit.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(_repository.Object);
    }

    [Fact]
    public async Task Get_PassesEveryFilterToTheRepository()
    {
        int?[] categoryIds = [1, 2];
        List<Product> products = [TestData.Product(TestData.Category())];
        _repository.Setup(r => r.Get("chair", "wood", 10, 200, categoryIds)).ReturnsAsync(products);

        IEnumerable<Product> result = await _service.Get("chair", "wood", 10, 200, categoryIds);

        Assert.Same(products, result);
        _repository.Verify(r => r.Get("chair", "wood", 10, 200, categoryIds), Times.Once);
    }

    [Fact]
    public async Task Get_WithoutFilters_PassesNulls()
    {
        _repository.Setup(r => r.Get(null, null, null, null, It.IsAny<int?[]>())).ReturnsAsync([]);

        Assert.Empty(await _service.Get(null, null, null, null, []));
    }
}
