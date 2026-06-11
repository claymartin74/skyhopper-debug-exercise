using FlightBooking.Core.Models;

namespace FlightBooking.Core.Services;

/// <summary>
/// Checks whether the layover between two consecutive segments is long enough
/// for a passenger to make the connection.
/// </summary>
public class ConnectionValidator
{
    /// <summary>Minimum legal connection time, in minutes.</summary>
    public const int MinimumConnectionMinutes = 45;

    /// <summary>
    /// Returns true when there is at least <see cref="MinimumConnectionMinutes"/>
    /// between landing on the <paramref name="arriving"/> flight and taking off
    /// on the <paramref name="departing"/> flight.
    /// </summary>
    public bool HasValidConnection(Segment arriving, Segment departing)
    {
        // Layover = time from when the first flight lands until the next one departs.
        TimeSpan layover = departing.Departure - arriving.Departure;
        return layover.TotalMinutes >= MinimumConnectionMinutes;
    }
}
