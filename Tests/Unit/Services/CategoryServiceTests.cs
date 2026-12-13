using Entity.Models;
using Moq;
using Repository;
using Service;
using Tests.Helpers;

namespace Tests.Unit.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repository = new();
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _service = new CategoryService(_repository.Object);
    }

    [Fact]
    public async Task Get_ReturnsTheCategoriesFromTheRepository()
    {
        List<Category> categories = [TestData.Category("Kitchen")];
        _repository.Setup(r => r.Get()).ReturnsAsync(categories);

        Assert.Same(categories, await _service.Get());
    }

    [Fact]
    public async Task Get_WithNoCategories_ReturnsEmpty()
    {
        _repository.Setup(r => r.Get()).ReturnsAsync([]);

        Assert.Empty(await _service.Get());
    }
}
