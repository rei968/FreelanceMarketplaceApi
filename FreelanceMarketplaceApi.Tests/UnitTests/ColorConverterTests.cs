using FreelanceMarketplaceApi.Services;
using Xunit;

namespace FreelanceMarketplaceApi.Tests.UnitTests;

public class ColorConverterTests
{
    private readonly ColorConverter _converter;

    public ColorConverterTests()
    {
        _converter = new ColorConverter();
    }

    [Theory]
    [InlineData(255, 255, 255, "#000000")]
    [InlineData(0, 0, 0, "#000000")]
    [InlineData(255, 0, 0, "#FF0000")]
    [InlineData(52, 152, 219, "#3498DB")]
    public void ToHex_ValidRgbValues_ReturnsFormattedHex(int r, int g, int b, string expectedHex)
    {
        string actualHex = _converter.ToHex(r, g, b);

        Assert.Equal(expectedHex, actualHex);
    }

    [Theory]
    [InlineData(-1, 100, 100)]
    [InlineData(100, 256, 100)]
    [InlineData(100, 100, 300)]
    public void ToHex_RgbOutOfRange_ThrowsArgumentOutOfRangeException(int r, int g, int b)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _converter.ToHex(r, g, b));
    }

    [Theory]
    [InlineData("#FFFFFF", 255, 255, 255)]
    [InlineData("#000000", 0, 0, 0)]
    [InlineData("FF0000", 255, 0, 0)]
    [InlineData("#3498db", 52, 152, 219)]
    [InlineData("#FFF", 255, 255, 255)]
    [InlineData("#000", 0, 0, 0)]
    public void ToRgb_ValidHexStrings_ReturnsCorrectRgbTuple(string hex, int expectedR, int expectedG, int expectedB)
    {
        var (r, g, b) = _converter.ToRgb(hex);

        Assert.Equal(expectedR, r);
        Assert.Equal(expectedG, g);
        Assert.Equal(expectedB, b);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("#12")]
    [InlineData("#12345")]
    [InlineData("#1234567")]
    [InlineData("#XYZ123")]
    public void ToRgb_InvalidHexStrings_ThrowsFormatException(string invalidHex)
    {
        Assert.Throws<FormatException>(() => _converter.ToRgb(invalidHex));
    }

    [Fact]
    public void ToRgb_NullHex_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _converter.ToRgb(null!));
    }

    [Theory]
    [InlineData(0, 0, 0, 0.0)]
    [InlineData(255, 255, 255, 255.0)]
    [InlineData(255, 0, 0, 54.21)]
    [InlineData(0, 255, 0, 182.38)]
    [InlineData(0, 0, 255, 18.41)]
    public void CalculateLuminance_ValidRgb_ReturnsExpectedLuminance(int r, int g, int b, double expectedLuminance)
    {
        double actualLuminance = _converter.CalculateLuminance(r, g, b);

        Assert.Equal(expectedLuminance, actualLuminance, 2);
    }

    [Theory]
    [InlineData(0, 0, 0, true)]
    [InlineData(50, 50, 50, true)]
    [InlineData(255, 255, 255, false)]
    [InlineData(200, 200, 200, false)]
    public void IsDarkColor_VariousColors_ReturnsCorrectClassification(int r, int g, int b, bool expectedIsDark)
    {
        bool actual = _converter.IsDarkColor(r, g, b);

        Assert.Equal(expectedIsDark, actual);
    }

    [Fact]
    public void CalculateLuminance_InvalidRgb_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _converter.CalculateLuminance(-5, 0, 0));
    }
}
