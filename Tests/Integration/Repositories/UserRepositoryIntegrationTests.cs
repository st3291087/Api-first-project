using DTO;
using Entity.Models;
using Microsoft.EntityFrameworkCore;
using Repository;
using Tests.Helpers;

namespace Tests.Integration.Repositories;

[Trait("Category", "Integration")]
public class UserRepositoryIntegrationTests : IntegrationTestBase
{
    private readonly UserRepository _repository;

    public UserRepositoryIntegrationTests(LocalDbFixture fixture) : base(fixture)
    {
        _repository = new UserRepository(Context);
    }

    [Fact]
    public async Task Post_InsertsARowWithAnIdentityId()
    {
        User created = await _repository.Post(TestData.User("new@test.com"));

        Assert.True(created.Id > 0);
        Context.ChangeTracker.Clear();
        Assert.Equal("new@test.com", (await Context.Users.SingleAsync(u => u.Id == created.Id)).Email);
    }

    [Fact]
    public async Task Get_ReturnsAllRows()
    {
        await SeedAsync(TestData.User("a@test.com"), TestData.User("b@test.com"));

        IEnumerable<User> users = await _repository.Get();

        Assert.Equal(2, users.Count());
    }

    [Fact]
    public async Task GetById_ReadsTheRowFromTheDatabase()
    {
        User seeded = TestData.User("read@test.com");
        await SeedAsync(seeded);

        User user = await _repository.Get(seeded.Id);

        Assert.Equal("read@test.com", user.Email);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNull()
    {
        Assert.Null(await _repository.Get(int.MaxValue));
    }

    [Fact]
    public async Task Login_TranslatesToSqlAndFindsTheUser()
    {
        await SeedAsync(TestData.User("login@test.com", "right"));

        Assert.NotNull(await _repository.Post(new UserloginDTO("right", "login@test.com")));
        Assert.Null(await _repository.Post(new UserloginDTO("wrong", "login@test.com")));
    }

    [Fact]
    public async Task Put_ExistingId_UpdatesTheRow()
    {
        User seeded = TestData.User("before@test.com");
        await SeedAsync(seeded);

        bool updated = await _repository.Put(seeded.Id, TestData.User("after@test.com"));

        Assert.True(updated);
        Context.ChangeTracker.Clear();
        Assert.Equal("after@test.com", (await Context.Users.SingleAsync(u => u.Id == seeded.Id)).Email);
    }

    [Fact]
    public async Task Put_UnknownId_ReturnsFalse()
    {
        Assert.False(await _repository.Put(int.MaxValue, TestData.User()));
    }
}
