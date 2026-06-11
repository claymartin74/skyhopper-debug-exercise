using FlightBooking.Core.Models;
using FlightBooking.Core.Services;
using Xunit;

namespace FlightBooking.Tests;

public class LoyaltyProgramTests
{
    private readonly LoyaltyProgram _program = new();

    [Fact]
    public void StandardMember_EarnsOnePointPerMile()
    {
        Assert.Equal(1000, _program.CalculatePointsEarned(1000, LoyaltyTier.Standard));
    }

    [Fact]
    public void ZeroMiles_EarnsNoPoints()
    {
        Assert.Equal(0, _program.CalculatePointsEarned(0, LoyaltyTier.Standard));
    }
}
