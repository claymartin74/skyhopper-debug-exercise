namespace FlightBooking.Core.Models;

/// <summary>
/// The charges and points calculated for a single passenger on a booking.
/// </summary>
public record PassengerCharge(Passenger Passenger, decimal Fare, decimal BaggageFees, int PointsEarned)
{
    /// <summary>Total amount this passenger pays (fare + baggage).</summary>
    public decimal Total => Fare + BaggageFees;
}

/// <summary>
/// The result of pricing a booking: the itinerary plus a charge line per passenger.
/// </summary>
public record BookingResult(Itinerary Itinerary, IReadOnlyList<PassengerCharge> Charges)
{
    /// <summary>Total amount payable across all passengers.</summary>
    public decimal GrandTotal => Charges.Sum(c => c.Total);
}
