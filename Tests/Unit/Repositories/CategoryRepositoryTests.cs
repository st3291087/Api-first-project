using Entity.Models;
using Repository;
using Tests.Helpers;

namespace Tests.Unit.Repositories;

public class CategoryRepositoryTests : IDisposable
{
    private readonly Project_APIContext _context = InMemoryContextFactory.Create();
    private readonly CategoryRepository _repository;

    public CategoryRepositoryTests()
    {
        _repository = new CategoryRepository(_context);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Get_ReturnsAllCategories()
    {
        _context.Categories.AddRange(TestData.Category("Kitchen"), TestData.Category("ChildrenRoom"));
        await _context.SaveChangesAsync();

        IEnumerable<Category> categories = await _repository.Get();

        Assert.Equal(["ChildrenRoom", "Kitchen"], categories.Select(c => c.CategoryName).Order());
    }

    [Fact]
    public async Task Get_WithNoCategories_ReturnsEmpty()
    {
        Assert.Empty(await _repository.Get());
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsTheCategory()
    {
        Category kitchen = TestData.Category("Kitchen");
        _context.Categories.Add(kitchen);
        await _context.SaveChangesAsync();

        Category category = await _repository.Get(kitchen.Id);

        Assert.Equal("Kitchen", category.CategoryName);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNull()
    {
        Assert.Null(await _repository.Get(999));
    }
}
