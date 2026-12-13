using DTO;
using Entity.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using Tests.Helpers;
using WebApi.Controllers;

namespace Tests.Unit.Controllers;

public class CategoryControllerTests
{
    private readonly Mock<ICategoryService> _categoryService = new();
    private readonly CategoryController _controller;

    public CategoryControllerTests()
    {
        _controller = new CategoryController(_categoryService.Object, MapperFactory.Create());
    }

    [Fact]
    public async Task Get_ReturnsOkWithCategoryDtos()
    {
        Category kitchen = TestData.Category("Kitchen");
        kitchen.Id = 2;
        _categoryService.Setup(s => s.Get()).ReturnsAsync([kitchen]);

        ActionResult<IEnumerable<CategoryDTO>> result = await _controller.Get();

        IEnumerable<CategoryDTO> categories = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(Assert.IsType<OkObjectResult>(result.Result).Value);
        Assert.Equal(new CategoryDTO(2, "Kitchen"), Assert.Single(categories));
    }

    [Fact]
    public async Task Get_WhenServiceReturnsNull_ReturnsNotFound()
    {
        _categoryService.Setup(s => s.Get()).ReturnsAsync((IEnumerable<Category>)null!);

        Assert.IsType<NotFoundResult>((await _controller.Get()).Result);
    }
}
