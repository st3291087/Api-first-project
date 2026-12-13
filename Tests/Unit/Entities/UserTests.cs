using Entity.Models;

namespace Tests.Unit.Entities;

public class UserTests
{
    [Fact]
    public void NewUser_HasAnEmptyOrdersCollection()
    {
        User user = new();

        Assert.NotNull(user.Orders);
        Assert.Empty(user.Orders);
    }

    [Fact]
    public void User_StoresItsProperties()
    {
        User user = new() { Id = 1, FirstName = "Riki", LastName = "Cohen", Email = "r@c.com", Password = "secret" };

        Assert.Equal((1, "Riki", "Cohen", "r@c.com", "secret"), (user.Id, user.FirstName, user.LastName, user.Email, user.Password));
    }
}
