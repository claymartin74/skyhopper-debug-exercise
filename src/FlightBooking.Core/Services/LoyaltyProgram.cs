using FlightBooking.Core.Models;

namespace FlightBooking.Core.Services;

/// <summary>
/// Calculates frequent-flyer points earned for a journey.
///
/// Rules:
///   * Members earn 1 point per mile flown, multiplied by their tier rate:
///       - Standard: 1.0x
///       - Silver:   1.5x
///       - Gold:     2.0x
///   * Points are always whole numbers (fractions are dropped).
/// </summary>
public class LoyaltyProgram
{
    public int CalculatePointsEarned(int miles, LoyaltyTier tier)
    {
        decimal multiplier = tier switch
        {
            LoyaltyTier.Silver => 1.5m,
            LoyaltyTier.Gold => 2.0m,
            _ => 1.0m
        };

        return miles * (int)multiplier;
    }
}
