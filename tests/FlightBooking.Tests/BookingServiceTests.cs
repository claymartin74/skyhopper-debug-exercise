using FlightBooking.Core.Models;
using FlightBooking.Core.Services;
using Xunit;

namespace FlightBooking.Tests;

public class BookingServiceTests
{
    private static Itinerary SampleItinerary() => new(new[]
    {
        new Segment("JFK", "LAX",
            new DateTime(2026, 1, 1, 8, 0, 0),
            new DateTime(2026, 1, 1, 14, 0, 0),
            baseFare: 300m,
            distanceMiles: 2475)
    });

    private readonly BookingService _service = new();

    [Fact]
    public void NoPassengers_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.CreateBooking(SampleItinerary(), Array.Empty<Passenger>()));
    }

    [Fact]
    public void ReturnsOneChargeLinePerPassenger()
    {
        var passengers = new[]
        {
            new Passenger("A", 30, LoyaltyTier.Standard),
            new Passenger("B", 30, LoyaltyTier.Standard),
        };

        var result = _service.CreateBooking(SampleItinerary(), passengers);

        Assert.Equal(2, result.Charges.Count);
        Assert.Equal(result.Charges.Sum(c => c.Total), result.GrandTotal);
    }
}
