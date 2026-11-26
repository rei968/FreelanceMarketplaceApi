using FreelanceMarketplaceApi.Services;
using FreelanceMarketplaceApi.Tests.TestData;
using Xunit;

namespace FreelanceMarketplaceApi.Tests.UnitTests;

public class DistanceServiceTests
{
    private readonly DistanceService _service;

    public DistanceServiceTests()
    {
        _service = new DistanceService();
    }

    [Fact]
    public void ToKilometers_StandardPositiveValue_ReturnsCorrectKilometers()
    {
        double meters = 2500.0;
        double expectedKilometers = 2.5;

        double actualKilometers = _service.ToKilometers(meters);

        Assert.Equal(expectedKilometers, actualKilometers);
    }

    [Fact]
    public void ToKilometers_NegativeValue_ThrowsArgumentOutOfRangeException()
    {
        double negativeMeters = -10.0;

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => _service.ToKilometers(negativeMeters));
        Assert.Equal("meters", exception.ParamName);
    }

    [Fact]
    public void CalculateTotalDistance_NullArgument_ThrowsArgumentNullException()
    {
        IEnumerable<double>? nullDistances = null;

        Assert.Throws<ArgumentNullException>(() => _service.CalculateTotalDistance(nullDistances!));
    }

    [Fact]
    public void FormatDistance_MetricKm_ReturnsNonNullStringWithCorrectPrefixAndUnits()
    {
        double meters = 1500.0;

        string formatted = _service.FormatDistance(meters, useImperial: false);

        Assert.NotNull(formatted);
        Assert.StartsWith("1.50", formatted);
        Assert.Contains("km", formatted);
    }

    [Fact]
    public void FormatDistance_MetricMeters_ReturnsStringEndingWithUnit()
    {
        double meters = 450.0;

        string formatted = _service.FormatDistance(meters, useImperial: false);

        Assert.Equal("450 m", formatted);
        Assert.EndsWith("m", formatted);
    }

    [Theory]
    [InlineData(0.0, 0.0)]
    [InlineData(1.0, 1000.0)]
    [InlineData(2.5, 2500.0)]
    [InlineData(10.0, 10000.0)]
    public void ToMeters_VariousKilometers_ReturnsExactMeters(double kilometers, double expectedMeters)
    {
        double actualMeters = _service.ToMeters(kilometers);

        Assert.Equal(expectedMeters, actualMeters);
        Assert.NotEqual(-1.0, actualMeters);
    }

    [Theory]
    [InlineData(0.0, true)]
    [InlineData(1500.0, true)]
    [InlineData(3000.0, true)]
    [InlineData(3000.1, false)]
    [InlineData(5000.0, false)]
    public void IsWalkableDistance_BoundaryAndNormalValues_ReturnsExpectedBoolean(double meters, bool expected)
    {
        bool result = _service.IsWalkableDistance(meters);

        if (expected)
        {
            Assert.True(result);
        }
        else
        {
            Assert.False(result);
        }
    }

    [Theory]
    [InlineData(1.0, 0.60, 0.65)]
    [InlineData(10.0, 6.20, 6.25)]
    [InlineData(42.195, 26.0, 26.5)]
    public void ToMiles_ValidKilometers_ReturnsValueWithinExpectedRange(double kilometers, double rangeMin, double rangeMax)
    {
        double miles = _service.ToMiles(kilometers);

        Assert.InRange(miles, rangeMin, rangeMax);
        Assert.NotInRange(miles, rangeMax + 10.0, rangeMax + 20.0);
    }

    [Theory]
    [InlineData(-0.001)]
    [InlineData(-50.0)]
    public void ToMeters_NegativeKilometers_ThrowsArgumentOutOfRangeException(double negativeKm)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _service.ToMeters(negativeKm));
    }

    public static IEnumerable<object[]> TotalDistanceMemberData =>
        new List<object[]>
        {
            new object[] { new List<double> { 100.0, 200.0, 300.0 }, 600.0 },
            new object[] { new List<double> { 0.0, 0.0, 0.0 }, 0.0 },
            new object[] { new List<double> { 1234.5, 6765.5 }, 8000.0 }
        };

    [Theory]
    [MemberData(nameof(TotalDistanceMemberData))]
    public void CalculateTotalDistance_ValidCollections_ReturnsExpectedSum(IEnumerable<double> distances, double expectedSum)
    {
        double actualSum = _service.CalculateTotalDistance(distances);

        Assert.Equal(expectedSum, actualSum);
    }

    public static IEnumerable<object[]> InvalidDistancesWithNegatives =>
        new List<object[]>
        {
            new object[] { new List<double> { 100.0, -5.0, 200.0 } },
            new object[] { new List<double> { -1.0 } }
        };

    [Theory]
    [MemberData(nameof(InvalidDistancesWithNegatives))]
    public void CalculateTotalDistance_CollectionWithNegativeValues_ThrowsArgumentException(IEnumerable<double> invalidDistances)
    {
        Assert.Throws<ArgumentException>(() => _service.CalculateTotalDistance(invalidDistances));
    }

    [Theory]
    [ClassData(typeof(DistanceClassData))]
    public void CalculateTotalDistance_UsingClassDataSource_ReturnsCorrectSum(IEnumerable<double> distances, double expectedSum)
    {
        double actualSum = _service.CalculateTotalDistance(distances);

        Assert.Equal(expectedSum, actualSum);
    }
}
