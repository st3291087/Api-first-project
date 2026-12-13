using AutoMapper;
using DTO;
using Entity.Models;
using Tests.Helpers;

namespace Tests.Unit.Controllers;

/// <summary>Tests the maps in WebApi/Mapper.cs (UserMappingProfile).</summary>
public class MapperTests
{
    private readonly IMapper _mapper = MapperFactory.Create();

    [Fact]
    public void User_MapsToResponseWithoutPassword()
    {
        User user = TestData.User("r@c.com", "secret");
        user.Id = 3;

        UserDTOResponse response = _mapper.Map<User, UserDTOResponse>(user);

        Assert.Equal(new UserDTOResponse(3, "Test", "User", "r@c.com"), response);
    }

    [Fact]
    public void UserRequest_MapsToUserWithPassword()
    {
        User user = _mapper.Map<UserDTORequest, User>(new UserDTORequest("Riki", "Cohen", "r@c.com", "secret"));

        Assert.Equal(("Riki", "Cohen", "r@c.com", "secret"), (user.FirstName, user.LastName, user.Email, user.Password));
        Assert.Equal(0, user.Id);
    }

    [Fact]
    public void Category_MapsToCategoryDto()
    {
        Category category = TestData.Category("Kitchen");
        category.Id = 2;

        Assert.Equal(new CategoryDTO(2, "Kitchen"), _mapper.Map<Category, CategoryDTO>(category));
    }

    [Fact]
    public void Product_MapsToDtoWithFlattenedCategoryName()
    {
        Product product = TestData.Product(TestData.Category("Kitchen"), "Chair", 100m, "Wooden chair");
        product.Id = 5;

        ProductDTO dto = _mapper.Map<Product, ProductDTO>(product);

        Assert.Equal(new ProductDTO(5, "Chair", "Kitchen", 100m, "Wooden chair", "Chair.png"), dto);
    }

    [Fact]
    public void Order_MapsToResponseWithItems()
    {
        Order order = new()
        {
            Id = 4,
            OrderDate = new DateTime(2026, 12, 1),
            OrderSum = 30,
            UserId = 1,
            OrderItems = [new OrderItem { ProductId = 3, Ouantity = 2 }]
        };

        OrderResDTO response = _mapper.Map<Order, OrderResDTO>(order);

        Assert.Equal((4, 30.0, 1), (response.Id, response.OrderSum, response.UserId));
        Assert.Equal(new OrderItemDTO(3, 2), Assert.Single(response.OrderItems));
    }

    [Fact]
    public void OrderRequest_MapsToOrderWithItems()
    {
        OrderReqDTO request = new(new DateTime(2026, 12, 1), 30, 1, [new OrderItemDTO(3, 2), new OrderItemDTO(4, 1)]);

        Order order = _mapper.Map<OrderReqDTO, Order>(request);

        Assert.Equal(1, order.UserId);
        Assert.Equal([3, 4], order.OrderItems.Select(i => i.ProductId!.Value));
        Assert.Equal([2.0, 1.0], order.OrderItems.Select(i => i.Ouantity!.Value));
    }

    [Fact]
    public void OrderItemDto_MapsBothWays()
    {
        OrderItem item = _mapper.Map<OrderItemDTO, OrderItem>(new OrderItemDTO(3, 2));

        Assert.Equal(new OrderItemDTO(3, 2), _mapper.Map<OrderItem, OrderItemDTO>(item));
    }
}
