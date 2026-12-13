using System.Text.Json;
using DTO;

namespace Tests.Unit.Dtos;

public class ProductDTOTests
{
    [Fact]
    public void ProductDTO_SerializesWithCamelCaseFieldsIncludingCategoryName()
    {
        ProductDTO product = new(1, "Chair", "Kitchen", 100m, "Wooden chair", "chair.png");

        string json = JsonSerializer.Serialize(product, JsonSerializerOptions.Web);

        Assert.Equal(
            """{"id":1,"productName":"Chair","categoryName":"Kitchen","price":100,"description":"Wooden chair","imageName":"chair.png"}""",
            json);
    }

    [Fact]
    public void ProductDTO_WithSameValues_AreEqual()
    {
        Assert.Equal(
            new ProductDTO(1, "Chair", "Kitchen", 100m, "d", "i.png"),
            new ProductDTO(1, "Chair", "Kitchen", 100m, "d", "i.png"));
    }
}
