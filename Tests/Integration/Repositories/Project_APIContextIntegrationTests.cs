using Entity.Models;
using Microsoft.EntityFrameworkCore;
using Tests.Helpers;

namespace Tests.Integration.Repositories;

[Trait("Category", "Integration")]
public class Project_APIContextIntegrationTests : IntegrationTestBase
{
    public Project_APIContextIntegrationTests(LocalDbFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task Schema_CanBeCreatedAndQueried()
    {
        Assert.True(await Context.Database.CanConnectAsync());
        Assert.Equal(0, await Context.Orders.CountAsync());
    }

    [Fact]
    public async Task Order_WithoutAnExistingUser_IsRejectedByTheForeignKey()
    {
        Context.Orders.Add(new Order { OrderDate = DateTime.Now, UserId = int.MaxValue });

        await Assert.ThrowsAsync<DbUpdateException>(() => Context.SaveChangesAsync());
    }

    [Fact]
    public async Task User_WithoutRequiredEmail_IsRejected()
    {
        User user = TestData.User();
        user.Email = null!;
        Context.Users.Add(user);

        await Assert.ThrowsAsync<DbUpdateException>(() => Context.SaveChangesAsync());
    }
}
