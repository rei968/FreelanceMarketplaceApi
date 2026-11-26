using System.Collections;

namespace FreelanceMarketplaceApi.Tests.TestData;

public class DistanceClassData : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return new object[] { new List<double>(), 0.0 };
        yield return new object[] { new List<double> { 1500.0 }, 1500.0 };
        yield return new object[] { new List<double> { 500.0, 1500.0, 3000.0 }, 5000.0 };
        yield return new object[] { new List<double> { 12.5, 37.5, 50.0 }, 100.0 };
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
