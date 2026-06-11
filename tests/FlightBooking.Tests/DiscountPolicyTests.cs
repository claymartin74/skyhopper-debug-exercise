using FlightBooking.Core.Models;
using FlightBooking.Core.Services;
using Xunit;

namespace FlightBooking.Tests;

public class DiscountPolicyTests
{
    private static Passenger Aged(int age) => new("Test Passenger", age, LoyaltyTier.Standard);

    private readonly DiscountPolicy _policy = new();

    [Fact]
    public void Infant_FliesFree()
    {
        Assert.Equal(0m, _policy.ApplyDiscount(400m, Aged(1)));
    }

    [Fact]
    public void Child_GetsTwentyFivePercentOff()
    {
        Assert.Equal(300m, _policy.ApplyDiscount(400m, Aged(8)));
    }

    [Fact]
    public void ChildUpperBoundary_ElevenStillGetsDiscount()
    {
        Assert.Equal(300m, _policy.ApplyDiscount(400m, Aged(11)));
    }

    [Fact]
    public void JustAboveChild_TwelveYearOldPaysFullFare()
    {
        Assert.Equal(400m, _policy.ApplyDiscount(400m, Aged(12)));
    }

    [Fact]
    public void Adult_PaysFullFare()
    {
        Assert.Equal(400m, _policy.ApplyDiscount(400m, Aged(40)));
    }

    [Fact]
    public void Senior_GetsTenPercentOff()
    {
        Assert.Equal(360m, _policy.ApplyDiscount(400m, Aged(70)));
    }

    [Fact]
    public void SeniorLowerBoundary_SixtyFiveGetsDiscount()
    {
        // The rules say "65 and older", so 65 should qualify.
        Assert.Equal(360m, _policy.ApplyDiscount(400m, Aged(65)));
    }
}
