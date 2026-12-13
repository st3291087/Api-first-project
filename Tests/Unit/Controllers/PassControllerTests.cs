using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebApi.Controllers;

namespace Tests.Unit.Controllers;

public class PassControllerTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void Post_ReturnsOkWithThePasswordScore(int score)
    {
        Mock<IPassService> passService = new();
        passService.Setup(p => p.Post("candidate")).Returns(score);
        PassController controller = new(passService.Object);

        IActionResult result = controller.Post("candidate");

        Assert.Equal(score, Assert.IsType<OkObjectResult>(result).Value);
    }
}
