using Service;

namespace Tests.Unit.Services;

public class PassServiceTests
{
    private readonly PassService _service = new();

    [Theory]
    [InlineData("123")]
    [InlineData("password")]
    [InlineData("aaaaaa")]
    public void Post_WeakPassword_ScoresBelowTheRequiredStrength(string password)
    {
        Assert.InRange(_service.Post(password), 0, 2);
    }

    [Theory]
    [InlineData("Very$trong-Pass-2026!")]
    [InlineData("correct horse battery staple")]
    public void Post_StrongPassword_ScoresAtLeastTheRequiredStrength(string password)
    {
        Assert.InRange(_service.Post(password), 3, 4);
    }

    [Fact]
    public void Post_EmptyPassword_ScoresZero()
    {
        Assert.Equal(0, _service.Post(""));
    }
}
