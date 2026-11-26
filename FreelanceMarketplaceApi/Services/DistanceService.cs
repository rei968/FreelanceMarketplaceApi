namespace FreelanceMarketplaceApi.Services;


public class DistanceService
{
    private const double MilesPerKilometer = 0.621371192;
    private const double FeetPerMeter = 3.28084;
    private const double WalkableDistanceThresholdMeters = 3000.0;

    
    public double ToKilometers(double meters)
    {
        if (meters < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(meters), "Відстань не може бути від'ємною.");
        }

        return meters / 1000.0;
    }

   
    public double ToMeters(double kilometers)
    {
        if (kilometers < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(kilometers), "Відстань не може бути від'ємною.");
        }

        return kilometers * 1000.0;
    }

   
    public double ToMiles(double kilometers)
    {
        if (kilometers < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(kilometers), "Відстань не може бути від'ємною.");
        }

        return kilometers * MilesPerKilometer;
    }

   
    public bool IsWalkableDistance(double meters)
    {
        if (meters < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(meters), "Відстань не може бути від'ємною.");
        }

        return meters <= WalkableDistanceThresholdMeters;
    }

  
    public double CalculateTotalDistance(IEnumerable<double> distancesInMeters)
    {
        ArgumentNullException.ThrowIfNull(distancesInMeters);

        var list = distancesInMeters.ToList();
        if (list.Any(d => d < 0))
        {
            throw new ArgumentException("Колекція містить від'ємні відстані.", nameof(distancesInMeters));
        }

        return list.Sum();
    }

    
    public string FormatDistance(double meters, bool useImperial = false)
    {
        if (meters < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(meters), "Відстань не може бути від'ємною.");
        }

        if (useImperial)
        {
            var miles = ToMiles(ToKilometers(meters));
            if (miles >= 1.0)
            {
                return FormattableString.Invariant($"{miles:F2} mi");
            }
            var feet = meters * FeetPerMeter;
            return FormattableString.Invariant($"{feet:F0} ft");
        }

        if (meters >= 1000.0)
        {
            var km = ToKilometers(meters);
            return FormattableString.Invariant($"{km:F2} km");
        }

        return FormattableString.Invariant($"{meters:F0} m");
    }
}
