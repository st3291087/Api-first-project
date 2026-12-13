using Entity.Models;
using Repository;
using Tests.Helpers;

namespace Tests.Unit.Repositories;

public class OredeRepositoryTests : IDisposable
{
    private readonly Project_APIContext _context = InMemoryContextFactory.Create();
    private readonly OredeRepository _repository;
    private readonly User _user = TestData.User();
    private readonly Product _chair;

    public OredeRepositoryTests()
    {
        _repository = new OredeRepository(_context);
        _chair = TestData.Product(TestData.Category());
        _context.AddRange(_user, _chair);
        _context.SaveChanges();
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Post_SavesTheOrderWithItsItems()
    {
        Order created = await _repository.Post(TestData.Order(_user, (_chair, 2)));

        Assert.True(created.Id > 0);
        OrderItem item = Assert.Single(_context.OrderItems);
        Assert.Equal(created.Id, item.OrderId);
        Assert.Equal(2, item.Ouantity);
    }

    [Fact]
    public async Task Get_ExistingId_ReturnsTheOrderWithItsItems()
    {
        Order seeded = TestData.Order(_user, (_chair, 2), (_chair, 1));
        _context.Orders.Add(seeded);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        Order order = await _repository.Get(seeded.Id);

        Assert.Equal(_user.Id, order.UserId);
        Assert.Equal(2, order.OrderItems.Count);
    }

    [Fact]
    public async Task Get_UnknownId_ReturnsNull()
    {
        Assert.Null(await _repository.Get(999));
    }
}
