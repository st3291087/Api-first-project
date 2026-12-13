using Entity;

namespace Tests.Unit.Entities;

public class LogUserTests
{
    [Fact]
    public void LogUser_StoresEmailAndPassword()
    {
        LogUser login = new() { Email = "r@c.com", Password = "secret" };

        Assert.Equal("r@c.com", login.Email);
        Assert.Equal("secret", login.Password);
    }
}
