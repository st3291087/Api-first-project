using System.Text.Json;
using DTO;

namespace Tests.Unit.Dtos;

public class OrderDTOTests
{
    [Fact]
    public void OrderReqDTO_KeepsTheValuesItWasCreatedWith()
    {
        DateTime date = new(2026, 12, 1);
        List<OrderItemDTO> items = [new OrderItemDTO(3, 2)];

        OrderReqDTO request = new(date, 99.5, 1, items);

        Assert.Equal(date, request.OrderDate);
        Assert.Equal(99.5, request.OrderSum);
        Assert.Equal(1, request.UserId);
        Assert.Same(items, request.OrderItems);
    }

    [Fact]
    public void OrderResDTO_SerializesIdAndItems()
    {
        OrderResDTO response = new(4, new DateTime(2026, 12, 1), 10, 1, [new OrderItemDTO(3, 2)]);

        string json = JsonSerializer.Serialize(response, JsonSerializerOptions.Web);

        Assert.Contains("\"id\":4", json);
        Assert.Contains("\"orderItems\":[{\"productId\":3,\"ouantity\":2}]", json);
    }

    [Fact]
    public void OrderItemDTO_WithSameValues_AreEqual()
    {
        Assert.Equal(new OrderItemDTO(3, 2), new OrderItemDTO(3, 2));
        Assert.NotEqual(new OrderItemDTO(3, 2), new OrderItemDTO(3, 5));
    }

    [Fact]
    public void OrderItemDTO_DeserializesFromTheJsonFieldOuantity()
    {
        OrderItemDTO? item = JsonSerializer.Deserialize<OrderItemDTO>("""{"productId":3,"ouantity":2}""", JsonSerializerOptions.Web);

        Assert.Equal(new OrderItemDTO(3, 2), item);
    }
}
