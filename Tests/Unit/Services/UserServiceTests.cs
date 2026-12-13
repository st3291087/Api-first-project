using DTO;
using Entity.Models;
using Moq;
using Repository;
using Service;
using Tests.Helpers;

namespace Tests.Unit.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly UserService _service;

    public UserServiceTests()
    {
        _service = new UserService(_repository.Object);
    }

    [Fact]
    public async Task Get_ReturnsTheUsersFromTheRepository()
    {
        List<User> users = [TestData.User("a@test.com"), TestData.User("b@test.com")];
        _repository.Setup(r => r.Get()).ReturnsAsync(users);

        Assert.Same(users, await _service.Get());
    }

    [Fact]
    public async Task GetById_ReturnsTheUserFromTheRepository()
    {
        User user = TestData.User();
        _repository.Setup(r => r.Get(5)).ReturnsAsync(user);

        Assert.Same(user, await _service.Get(5));
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNull()
    {
        _repository.Setup(r => r.Get(It.IsAny<int>())).ReturnsAsync((User)null!);

        Assert.Null(await _service.Get(999));
    }

    [Fact]
    public async Task Post_SavesTheUserThroughTheRepository()
    {
        User user = TestData.User();
        _repository.Setup(r => r.Post(user)).ReturnsAsync(user);

        Assert.Same(user, await _service.Post(user));
        _repository.Verify(r => r.Post(user), Times.Once);
    }

    [Fact]
    public async Task Login_ReturnsTheUserTheRepositoryFound()
    {
        UserloginDTO login = new("secret", "a@test.com");
        User user = TestData.User("a@test.com");
        _repository.Setup(r => r.Post(login)).ReturnsAsync(user);

        Assert.Same(user, await _service.Post(login));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Put_ReturnsWhetherTheRepositoryUpdated(bool repositoryResult)
    {
        User user = TestData.User();
        _repository.Setup(r => r.Put(3, user)).ReturnsAsync(repositoryResult);

        Assert.Equal(repositoryResult, await _service.Put(3, user));
    }
}
