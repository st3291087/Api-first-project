using Entity.Models;
using Moq;
using Repository;
using Service;

namespace Tests.Unit.Services;

public class OrderServiceTests
{
    private readonly Mock<IOredeRepository> _repository = new();
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _service = new OrderService(_repository.Object);
    }

    [Fact]
    public async Task Post_SavesTheOrderThroughTheRepository()
    {
        Order order = new() { UserId = 1 };
        _repository.Setup(r => r.Post(order)).ReturnsAsync(order);

        Assert.Same(order, await _service.Post(order));
        _repository.Verify(r => r.Post(order), Times.Once);
    }

    [Fact]
    public async Task Get_ReturnsTheOrderFromTheRepository()
    {
        Order order = new() { Id = 4 };
        _repository.Setup(r => r.Get(4)).ReturnsAsync(order);

        Assert.Same(order, await _service.Get(4));
    }

    [Fact]
    public async Task Get_UnknownId_ReturnsNull()
    {
        _repository.Setup(r => r.Get(It.IsAny<int>())).ReturnsAsync((Order)null!);

        Assert.Null(await _service.Get(999));
    }
}
