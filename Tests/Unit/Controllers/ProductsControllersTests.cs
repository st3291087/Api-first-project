using DTO;
using Entity.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using Tests.Helpers;
using WebApi.Controllers;

namespace Tests.Unit.Controllers;

public class ProductsControllersTests
{
    private readonly Mock<IProductService> _productService = new();
    private readonly ProductsControllers _controller;

    public ProductsControllersTests()
    {
        _controller = new ProductsControllers(_productService.Object, MapperFactory.Create());
    }

    [Fact]
    public async Task Get_ReturnsOkWithProductsAndTheirCategoryName()
    {
        Product chair = TestData.Product(TestData.Category("Kitchen"), "Chair", 100m);
        chair.Id = 5;
        _productService.Setup(s => s.Get(null, null, null, null, It.IsAny<int?[]>())).ReturnsAsync([chair]);

        ActionResult<IEnumerable<ProductDTO>> result = await _controller.Get(null, null, null, null, []);

        IEnumerable<ProductDTO> products = Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(Assert.IsType<OkObjectResult>(result.Result).Value);
        ProductDTO product = Assert.Single(products);
        Assert.Equal(5, product.id);
        Assert.Equal("Kitchen", product.CategoryName);
    }

    [Fact]
    public async Task Get_WithNoMatch_ReturnsOkWithEmptyList()
    {
        _productService.Setup(s => s.Get(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()))
            .ReturnsAsync([]);

        ActionResult<IEnumerable<ProductDTO>> result = await _controller.Get("none", null, null, null, []);

        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(Assert.IsType<OkObjectResult>(result.Result).Value));
    }

    [Fact]
    public async Task Get_PassesTheQueryFiltersToTheService()
    {
        int?[] categoryIds = [2];
        _productService.Setup(s => s.Get("chair", "wood", 10, 200, categoryIds)).ReturnsAsync([]);

        await _controller.Get("chair", "wood", 10, 200, categoryIds);

        _productService.Verify(s => s.Get("chair", "wood", 10, 200, categoryIds), Times.Once);
    }
}
