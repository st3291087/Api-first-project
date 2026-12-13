using Entity.Models;
using Microsoft.EntityFrameworkCore;
using Repository;
using Tests.Helpers;

namespace Tests.Integration.Repositories;

[Trait("Category", "Integration")]
public class OredeRepositoryIntegrationTests : IntegrationTestBase
{
    private readonly OredeRepository _repository;

    public OredeRepositoryIntegrationTests(LocalDbFixture fixture) : base(fixture)
    {
        _repository = new OredeRepository(Context);
    }

    private async Task<(User User, Product Product)> SeedUserAndProductAsync()
    {
        User user = TestData.User();
        Product product = TestData.Product(TestData.Category());
        Context.AddRange(user, product);
        await Context.SaveChangesAsync();
        return (user, product);
    }

    [Fact]
    public async Task Post_TwoOrders_GetDifferentDatabaseGeneratedIds()
    {
        (User user, Product product) = await SeedUserAndProductAsync();

        Order first = await _repository.Post(TestData.Order(user, (product, 1)));
        Order second = await _repository.Post(TestData.Order(user, (product, 2)));

        Assert.True(first.Id > 0);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public async Task Post_SavesItemsWithForeignKeys()
    {
        (User user, Product product) = await SeedUserAndProductAsync();

        Order created = await _repository.Post(TestData.Order(user, (product, 3)));

        Context.ChangeTracker.Clear();
        OrderItem item = await Context.OrderItems.SingleAsync(i => i.OrderId == created.Id);
        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(3, item.Ouantity);
    }

    [Fact]
    public async Task Get_ReturnsTheOrderWithItsItems()
    {
        (User user, Product product) = await SeedUserAndProductAsync();
        Order created = await _repository.Post(TestData.Order(user, (product, 1), (product, 2)));
        Context.ChangeTracker.Clear();

        Order order = await _repository.Get(created.Id);

        Assert.Equal(user.Id, order.UserId);
        Assert.Equal(2, order.OrderItems.Count);
    }

    [Fact]
    public async Task Get_UnknownId_ReturnsNull()
    {
        Assert.Null(await _repository.Get(int.MaxValue));
    }
}
