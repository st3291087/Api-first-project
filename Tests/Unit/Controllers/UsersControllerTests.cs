using DTO;
using Entity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Service;
using Tests.Helpers;
using WebApi.Controllers;

namespace Tests.Unit.Controllers;

public class UsersControllerTests
{
    private const int StrongScore = 4;
    private const int WeakScore = 1;

    private readonly Mock<IUserService> _userService = new();
    private readonly Mock<IPassService> _passService = new();
    private readonly UsersController _controller;

    public UsersControllerTests()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["PasswordString"] = "3" })
            .Build();
        _controller = new UsersController(
            _userService.Object, configuration, NullLogger<UsersController>.Instance, _passService.Object, MapperFactory.Create());
    }

    private static UserDTORequest Request(string password = "any") => new("Riki", "Cohen", "riki@test.com", password);

    private static User StoredUser(int id = 1)
    {
        User user = TestData.User("riki@test.com", "secret");
        user.Id = id;
        return user;
    }

    [Fact]
    public async Task Get_ReturnsOkWithAllUsersAsDtos()
    {
        _userService.Setup(s => s.Get()).ReturnsAsync([StoredUser(1), StoredUser(2)]);

        ActionResult<IEnumerable<UserDTOResponse>> result = await _controller.Get();

        OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal([1, 2], Assert.IsAssignableFrom<IEnumerable<UserDTOResponse>>(ok.Value).Select(u => u.id));
    }

    [Fact]
    public async Task Get_WhenServiceReturnsNull_ReturnsNotFound()
    {
        _userService.Setup(s => s.Get()).ReturnsAsync((IEnumerable<User>)null!);

        Assert.IsType<NotFoundResult>((await _controller.Get()).Result);
    }

    [Fact]
    public async Task GetById_ExistingUser_ReturnsOkWithoutPassword()
    {
        _userService.Setup(s => s.Get(1)).ReturnsAsync(StoredUser(1));

        ActionResult<UserDTOResponse> result = await _controller.Get(1);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(new UserDTOResponse(1, "Test", "User", "riki@test.com"), ok.Value);
    }

    [Fact]
    public async Task GetById_UnknownUser_ReturnsNotFound()
    {
        _userService.Setup(s => s.Get(It.IsAny<int>())).ReturnsAsync((User)null!);

        Assert.IsType<NotFoundResult>((await _controller.Get(999)).Result);
    }

    [Fact]
    public async Task Post_WeakPassword_ReturnsBadRequestAndSavesNothing()
    {
        _passService.Setup(p => p.Post("weak")).Returns(WeakScore);

        ActionResult<UserDTORequest> result = await _controller.Post(Request("weak"));

        Assert.IsType<BadRequestObjectResult>(result.Result);
        _userService.Verify(s => s.Post(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Post_StrongPassword_ReturnsCreatedAtGetById()
    {
        _passService.Setup(p => p.Post(It.IsAny<string>())).Returns(StrongScore);
        _userService.Setup(s => s.Post(It.IsAny<User>())).ReturnsAsync(StoredUser(7));

        ActionResult<UserDTORequest> result = await _controller.Post(Request("Very$trong-Pass-2026!"));

        CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(UsersController.Get), created.ActionName);
        Assert.Equal(7, created.RouteValues!["id"]);
        Assert.Equal(7, Assert.IsType<UserDTOResponse>(created.Value).id);
    }

    [Fact]
    public async Task Post_MapsTheRequestToTheSavedUser()
    {
        _passService.Setup(p => p.Post(It.IsAny<string>())).Returns(StrongScore);
        _userService.Setup(s => s.Post(It.IsAny<User>())).ReturnsAsync(StoredUser());

        await _controller.Post(Request("Very$trong-Pass-2026!"));

        _userService.Verify(s => s.Post(It.Is<User>(u =>
            u.FirstName == "Riki" && u.Email == "riki@test.com" && u.Password == "Very$trong-Pass-2026!")));
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkWithTheUser()
    {
        UserloginDTO login = new("secret", "riki@test.com");
        _userService.Setup(s => s.Post(login)).ReturnsAsync(StoredUser(3));

        ActionResult<UserDTOResponse> result = await _controller.Post(login);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(3, Assert.IsType<UserDTOResponse>(ok.Value).id);
    }

    [Fact]
    public async Task Login_WrongCredentials_ReturnsUnauthorized()
    {
        _userService.Setup(s => s.Post(It.IsAny<UserloginDTO>())).ReturnsAsync((User)null!);

        ActionResult<UserDTOResponse> result = await _controller.Post(new UserloginDTO("wrong", "riki@test.com"));

        Assert.IsType<UnauthorizedResult>(result.Result);
    }

    [Fact]
    public async Task Put_WeakPassword_ReturnsBadRequestAndUpdatesNothing()
    {
        _passService.Setup(p => p.Post(It.IsAny<string>())).Returns(WeakScore);

        ActionResult result = await _controller.Put(1, Request("weak"));

        Assert.IsType<BadRequestObjectResult>(result);
        _userService.Verify(s => s.Put(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Put_UnknownUser_ReturnsNotFound()
    {
        _passService.Setup(p => p.Post(It.IsAny<string>())).Returns(StrongScore);
        _userService.Setup(s => s.Put(999, It.IsAny<User>())).ReturnsAsync(false);

        Assert.IsType<NotFoundResult>(await _controller.Put(999, Request()));
    }

    [Fact]
    public async Task Put_ExistingUser_ReturnsNoContent()
    {
        _passService.Setup(p => p.Post(It.IsAny<string>())).Returns(StrongScore);
        _userService.Setup(s => s.Put(1, It.IsAny<User>())).ReturnsAsync(true);

        Assert.IsType<NoContentResult>(await _controller.Put(1, Request()));
    }

    [Fact]
    public async Task Put_UsesThePasswordThresholdFromConfiguration()
    {
        IConfiguration strictConfiguration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["PasswordString"] = "4" })
            .Build();
        UsersController strictController = new(
            _userService.Object, strictConfiguration, NullLogger<UsersController>.Instance, _passService.Object, MapperFactory.Create());
        _passService.Setup(p => p.Post(It.IsAny<string>())).Returns(3);

        Assert.IsType<BadRequestObjectResult>(await strictController.Put(1, Request()));
    }
}
