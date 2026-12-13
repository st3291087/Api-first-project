using Entity.Models;
using Repository;
using Tests.Helpers;

namespace Tests.Integration.Repositories;

[Trait("Category", "Integration")]
public class CategoryRepositoryIntegrationTests : IntegrationTestBase
{
    private readonly CategoryRepository _repository;

    public CategoryRepositoryIntegrationTests(LocalDbFixture fixture) : base(fixture)
    {
        _repository = new CategoryRepository(Context);
    }

    [Fact]
    public async Task Get_ReturnsAllRows()
    {
        await SeedAsync(TestData.Category("Kitchen"), TestData.Category("ChildrenRoom"));

        IEnumerable<Category> categories = await _repository.Get();

        Assert.Equal(["ChildrenRoom", "Kitchen"], categories.Select(c => c.CategoryName).Order());
    }

    [Fact]
    public async Task GetById_ReadsTheRowFromTheDatabase()
    {
        Category seeded = TestData.Category("Kitchen");
        await SeedAsync(seeded);

        Category category = await _repository.Get(seeded.Id);

        Assert.Equal("Kitchen", category.CategoryName);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNull()
    {
        Assert.Null(await _repository.Get(int.MaxValue));
    }
}
