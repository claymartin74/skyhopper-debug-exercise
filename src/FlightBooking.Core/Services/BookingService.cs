using FlightBooking.Core.Models;

namespace FlightBooking.Core.Services;

/// <summary>
/// Prices a complete booking by combining the fare, discount, baggage and
/// loyalty calculators for every passenger.
/// </summary>
public class BookingService
{
    private readonly FareCalculator _fareCalculator = new();
    private readonly DiscountPolicy _discountPolicy = new();
    private readonly BaggageCalculator _baggageCalculator = new();
    private readonly LoyaltyProgram _loyaltyProgram = new();

    public BookingResult CreateBooking(Itinerary itinerary, IReadOnlyList<Passenger> passengers)
    {
        if (passengers is null || passengers.Count == 0)
        {
            throw new ArgumentException("A booking must have at least one passenger.", nameof(passengers));
        }

        decimal baseFare = _fareCalculator.CalculateBaseFare(itinerary);

        var charges = new List<PassengerCharge>();
        foreach (var passenger in passengers)
        {
            decimal fare = _discountPolicy.ApplyDiscount(baseFare, passenger);
            decimal baggage = _baggageCalculator.CalculateFees(passenger.CheckedBags);
            int points = _loyaltyProgram.CalculatePointsEarned(itinerary.TotalMiles, passenger.Tier);

            charges.Add(new PassengerCharge(passenger, fare, baggage, points));
        }

        return new BookingResult(itinerary, charges);
    }
}
