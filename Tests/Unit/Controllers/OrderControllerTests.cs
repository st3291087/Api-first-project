using DTO;
using Entity.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using Tests.Helpers;
using WebApi.Controllers;

namespace Tests.Unit.Controllers;

public class OrderControllerTests
{
    private readonly Mock<IOrderService> _orderService = new();
    private readonly OrderController _controller;

    public OrderControllerTests()
    {
        _controller = new OrderController(_orderService.Object, MapperFactory.Create());
    }

    private static Order StoredOrder(int id) => new()
    {
        Id = id,
        OrderDate = new DateTime(2026, 12, 1),
        OrderSum = 30,
        UserId = 1,
        OrderItems = [new OrderItem { ProductId = 3, Ouantity = 2 }]
    };

    [Fact]
    public async Task Get_ExistingOrder_ReturnsOkWithItems()
    {
        _orderService.Setup(s => s.Get(4)).ReturnsAsync(StoredOrder(4));

        ActionResult<OrderResDTO> result = await _controller.Get(4);

        OrderResDTO order = Assert.IsType<OrderResDTO>(Assert.IsType<OkObjectResult>(result.Result).Value);
        Assert.Equal(4, order.Id);
        Assert.Equal(new OrderItemDTO(3, 2), Assert.Single(order.OrderItems));
    }

    [Fact]
    public async Task Get_UnknownOrder_ReturnsNotFound()
    {
        _orderService.Setup(s => s.Get(It.IsAny<int>())).ReturnsAsync((Order)null!);

        Assert.IsType<NotFoundResult>((await _controller.Get(999)).Result);
    }

    [Fact]
    public async Task Post_SavesTheMappedOrderAndReturnsCreated()
    {
        OrderReqDTO request = new(new DateTime(2026, 12, 1), 30, 1, [new OrderItemDTO(3, 2)]);
        _orderService.Setup(s => s.Post(It.IsAny<Order>()))
            .Callback<Order>(order => order.Id = 9)
            .ReturnsAsync((Order order) => order);

        ActionResult<OrderResDTO> result = await _controller.Post(request);

        CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(OrderController.Get), created.ActionName);
        Assert.Equal(9, created.RouteValues!["id"]);
        _orderService.Verify(s => s.Post(It.Is<Order>(o =>
            o.UserId == 1 && o.OrderItems.Single().ProductId == 3 && o.OrderItems.Single().Ouantity == 2)));
    }
}
