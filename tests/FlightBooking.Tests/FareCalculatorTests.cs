using FlightBooking.Core.Models;
using FlightBooking.Core.Services;
using Xunit;

namespace FlightBooking.Tests;

public class FareCalculatorTests
{
    private static Segment Leg(decimal baseFare) =>
        new("AAA", "BBB", new DateTime(2026, 1, 1, 8, 0, 0), new DateTime(2026, 1, 1, 10, 0, 0), baseFare, 500);

    [Fact]
    public void NonStop_HasNoConnectionFee()
    {
        var itinerary = new Itinerary(new[] { Leg(200m) });

        var fare = new FareCalculator().CalculateBaseFare(itinerary);

        // One segment => zero connections => just the base fare.
        Assert.Equal(200m, fare);
    }

    [Fact]
    public void OneConnection_AddsASingleConnectionFee()
    {
        var itinerary = new Itinerary(new[] { Leg(100m), Leg(150m) });

        var fare = new FareCalculator().CalculateBaseFare(itinerary);

        // 100 + 150 + one $25 connection fee.
        Assert.Equal(275m, fare);
    }

    [Fact]
    public void TwoConnections_AddTwoConnectionFees()
    {
        var itinerary = new Itinerary(new[] { Leg(100m), Leg(100m), Leg(100m) });

        var fare = new FareCalculator().CalculateBaseFare(itinerary);

        // 300 + two $25 connection fees.
        Assert.Equal(350m, fare);
    }
}
