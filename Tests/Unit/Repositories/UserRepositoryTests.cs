using DTO;
using Entity.Models;
using Repository;
using Tests.Helpers;

namespace Tests.Unit.Repositories;

public class UserRepositoryTests : IDisposable
{
    private readonly Project_APIContext _context = InMemoryContextFactory.Create();
    private readonly UserRepository _repository;

    public UserRepositoryTests()
    {
        _repository = new UserRepository(_context);
    }

    public void Dispose() => _context.Dispose();

    private async Task<User> SeedUserAsync(string email = "user@test.com", string password = "secret")
    {
        User user = TestData.User(email, password);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    [Fact]
    public async Task Get_ReturnsAllUsers()
    {
        await SeedUserAsync("a@test.com");
        await SeedUserAsync("b@test.com");

        IEnumerable<User> users = await _repository.Get();

        Assert.Equal(["a@test.com", "b@test.com"], users.Select(u => u.Email).Order());
    }

    [Fact]
    public async Task Get_WithNoUsers_ReturnsEmpty()
    {
        Assert.Empty(await _repository.Get());
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsTheUser()
    {
        User seeded = await SeedUserAsync();

        User user = await _repository.Get(seeded.Id);

        Assert.Equal("user@test.com", user.Email);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNull()
    {
        Assert.Null(await _repository.Get(999));
    }

    [Fact]
    public async Task Post_SavesTheUserAndAssignsAnId()
    {
        User created = await _repository.Post(TestData.User("new@test.com"));

        Assert.True(created.Id > 0);
        Assert.Equal("new@test.com", _context.Users.Single().Email);
    }

    [Fact]
    public async Task Login_WithCorrectEmailAndPassword_ReturnsTheUser()
    {
        await SeedUserAsync("login@test.com", "right");

        User user = await _repository.Post(new UserloginDTO("right", "login@test.com"));

        Assert.Equal("login@test.com", user.Email);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsNull()
    {
        await SeedUserAsync("login@test.com", "right");

        Assert.Null(await _repository.Post(new UserloginDTO("wrong", "login@test.com")));
    }

    [Fact]
    public async Task Login_WithUnknownEmail_ReturnsNull()
    {
        await SeedUserAsync("login@test.com", "right");

        Assert.Null(await _repository.Post(new UserloginDTO("right", "other@test.com")));
    }

    [Fact]
    public async Task Put_ExistingId_UpdatesTheUserAndReturnsTrue()
    {
        User seeded = await SeedUserAsync();
        User changes = TestData.User("changed@test.com", "new-password");
        changes.FirstName = "Changed";

        bool updated = await _repository.Put(seeded.Id, changes);

        Assert.True(updated);
        User stored = _context.Users.Single();
        Assert.Equal(seeded.Id, stored.Id);
        Assert.Equal("Changed", stored.FirstName);
        Assert.Equal("changed@test.com", stored.Email);
    }

    [Fact]
    public async Task Put_UnknownId_ReturnsFalseAndAddsNothing()
    {
        bool updated = await _repository.Put(999, TestData.User());

        Assert.False(updated);
        Assert.Empty(_context.Users);
    }
}
