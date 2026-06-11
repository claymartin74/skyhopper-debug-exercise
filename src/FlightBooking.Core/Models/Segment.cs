namespace FlightBooking.Core.Models;

/// <summary>
/// A single non-stop flight leg between two airports.
/// </summary>
public class Segment
{
    public string Origin { get; }
    public string Destination { get; }
    public DateTime Departure { get; }
    public DateTime Arrival { get; }
    public decimal BaseFare { get; }
    public int DistanceMiles { get; }

    public Segment(
        string origin,
        string destination,
        DateTime departure,
        DateTime arrival,
        decimal baseFare,
        int distanceMiles)
    {
        Origin = origin;
        Destination = destination;
        Departure = departure;
        Arrival = arrival;
        BaseFare = baseFare;
        DistanceMiles = distanceMiles;
    }
}
