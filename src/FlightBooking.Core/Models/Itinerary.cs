namespace FlightBooking.Core.Models;

/// <summary>
/// A full journey made up of one or more <see cref="Segment"/>s flown in order.
/// A single-segment itinerary is a non-stop; additional segments are connections.
/// </summary>
public class Itinerary
{
    public IReadOnlyList<Segment> Segments { get; }

    public Itinerary(IReadOnlyList<Segment> segments)
    {
        if (segments is null || segments.Count == 0)
        {
            throw new ArgumentException("An itinerary must have at least one segment.", nameof(segments));
        }

        Segments = segments;
    }

    /// <summary>Airport the journey starts from.</summary>
    public string Origin => Segments[0].Origin;

    /// <summary>Total distance flown across every segment.</summary>
    public int TotalMiles => Segments.Sum(s => s.DistanceMiles);
}
