using Entity;

namespace Tests.Unit.Entities;

public class LoguserTests
{
    [Fact]
    public void Loguser_StoresEmailAndPassword()
    {
        loguser login = new() { Email = "r@c.com", Password = "secret" };

        Assert.Equal("r@c.com", login.Email);
        Assert.Equal("secret", login.Password);
    }
}
