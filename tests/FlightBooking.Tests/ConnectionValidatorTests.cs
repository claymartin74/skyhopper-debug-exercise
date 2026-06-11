using FlightBooking.Core.Models;
using FlightBooking.Core.Services;
using Xunit;

namespace FlightBooking.Tests;

public class ConnectionValidatorTests
{
    private readonly ConnectionValidator _validator = new();

    private static Segment Flight(string origin, string destination, string depart, string arrive)
    {
        var day = new DateTime(2026, 1, 1);
        return new Segment(
            origin,
            destination,
            day.Add(TimeSpan.Parse(depart)),
            day.Add(TimeSpan.Parse(arrive)),
            baseFare: 100m,
            distanceMiles: 500);
    }

    [Fact]
    public void ComfortableLayover_IsValid()
    {
        var arriving = Flight("JFK", "ORD", "08:00", "09:30");
        var departing = Flight("ORD", "LAX", "10:30", "13:00"); // 60-minute layover

        Assert.True(_validator.HasValidConnection(arriving, departing));
    }

    [Fact]
    public void ExactlyMinimumLayover_IsValid()
    {
        var arriving = Flight("JFK", "ORD", "08:00", "10:00");
        var departing = Flight("ORD", "LAX", "10:45", "13:00"); // exactly 45 minutes

        Assert.True(_validator.HasValidConnection(arriving, departing));
    }

    [Fact]
    public void TightLayover_IsTooShort()
    {
        var arriving = Flight("JFK", "ORD", "08:00", "09:30");
        var departing = Flight("ORD", "LAX", "10:00", "13:00"); // only 30 minutes after landing

        Assert.False(_validator.HasValidConnection(arriving, departing));
    }
}
