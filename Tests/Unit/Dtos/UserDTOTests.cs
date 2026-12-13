using System.Text.Json;
using DTO;
using Tests.Helpers;

namespace Tests.Unit.Dtos;

public class UserDTOTests
{
    private static UserDTORequest ValidRequest() => new("Riki", "Cohen", "riki@test.com", "Pa$$w0rd-Strong!");

    [Fact]
    public void UserDTORequest_WithAllFields_IsValid()
    {
        Assert.Empty(DtoValidator.InvalidMembers(ValidRequest()));
    }

    [Theory]
    [InlineData(nameof(UserDTORequest.FirstName))]
    [InlineData(nameof(UserDTORequest.LastName))]
    [InlineData(nameof(UserDTORequest.Email))]
    [InlineData(nameof(UserDTORequest.Password))]
    public void UserDTORequest_WithMissingField_IsInvalid(string field)
    {
        UserDTORequest request = field switch
        {
            nameof(UserDTORequest.FirstName) => ValidRequest() with { FirstName = null! },
            nameof(UserDTORequest.LastName) => ValidRequest() with { LastName = null! },
            nameof(UserDTORequest.Email) => ValidRequest() with { Email = null! },
            _ => ValidRequest() with { Password = null! }
        };

        Assert.Contains(field, DtoValidator.InvalidMembers(request));
    }

    [Fact]
    public void UserDTORequest_WithBadEmail_IsInvalid()
    {
        UserDTORequest request = ValidRequest() with { Email = "not-an-email" };

        Assert.Equal([nameof(UserDTORequest.Email)], DtoValidator.InvalidMembers(request));
    }

    [Fact]
    public void UserloginDTO_WithEmailAndPassword_IsValid()
    {
        Assert.Empty(DtoValidator.InvalidMembers(new UserloginDTO("secret", "riki@test.com")));
    }

    [Fact]
    public void UserloginDTO_WithBadEmail_IsInvalid()
    {
        Assert.Contains(nameof(UserloginDTO.Email), DtoValidator.InvalidMembers(new UserloginDTO("secret", "riki")));
    }

    [Fact]
    public void UserloginDTO_WithMissingPassword_IsInvalid()
    {
        Assert.Contains(nameof(UserloginDTO.Password), DtoValidator.InvalidMembers(new UserloginDTO(null!, "riki@test.com")));
    }

    [Fact]
    public void UserDTOResponse_HasNoPasswordProperty()
    {
        Assert.Null(typeof(UserDTOResponse).GetProperty("Password"));
    }

    [Fact]
    public void UserDTOResponse_SerializesWithTheFieldNamesTheFrontendReads()
    {
        string json = JsonSerializer.Serialize(new UserDTOResponse(7, "Riki", "Cohen", "riki@test.com"), JsonSerializerOptions.Web);

        Assert.Equal("""{"id":7,"firstName":"Riki","lastName":"Cohen","email":"riki@test.com"}""", json);
    }
}
