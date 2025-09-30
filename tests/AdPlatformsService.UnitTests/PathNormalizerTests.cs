using AdPlatformsService.Infrastructure.Normalization;

namespace AdPlatformsService.UnitTests;

public class PathNormalizerTests
{
    [Theory]
    [InlineData("/ru", "/ru")]
    [InlineData("ru", "/ru")]
    [InlineData("/RU/SVRD/REvda/", "/ru/svrd/revda")]
    [InlineData("/ru//svrd///revda", "/ru/svrd/revda")]
    [InlineData("\\ru\\svrd", "/ru/svrd")]
    public void TryNormalize_Valid_ReturnsNormalized(string input, string expected)
    {
        var n = new PathNormalizer();
        var ok = n.TryNormalize(input, out var norm);
        Assert.True(ok);
        Assert.Equal(expected, norm);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void TryNormalize_Invalid_ReturnsFalse(string input)
    {
        var n = new PathNormalizer();
        var ok = n.TryNormalize(input, out var _);
        Assert.False(ok);
    }
}



