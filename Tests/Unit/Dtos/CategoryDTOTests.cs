using System.Text.Json;
using DTO;

namespace Tests.Unit.Dtos;

public class CategoryDTOTests
{
    [Fact]
    public void CategoryDTO_SerializesIdAndName()
    {
        string json = JsonSerializer.Serialize(new CategoryDTO(2, "Kitchen"), JsonSerializerOptions.Web);

        Assert.Equal("""{"id":2,"categoryName":"Kitchen"}""", json);
    }

    [Fact]
    public void CategoryDTO_WithSameValues_AreEqual()
    {
        Assert.Equal(new CategoryDTO(2, "Kitchen"), new CategoryDTO(2, "Kitchen"));
        Assert.NotEqual(new CategoryDTO(2, "Kitchen"), new CategoryDTO(3, "Kitchen"));
    }
}
