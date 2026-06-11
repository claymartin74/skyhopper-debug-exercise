using FlightBooking.Core.Models;

namespace FlightBooking.Core.Services;

/// <summary>
/// Works out checked-baggage fees.
///
/// Rules:
///   * The first checked bag is free.
///   * Each additional checked bag costs a flat <see cref="AdditionalBagFee"/>.
///   * Every bag heavier than <see cref="WeightLimitKg"/> kg incurs an
///     <see cref="OverweightFee"/> surcharge (charged per overweight bag).
/// </summary>
public class BaggageCalculator
{
    public const decimal AdditionalBagFee = 40m;
    public const decimal OverweightFee = 75m;
    public const decimal WeightLimitKg = 23m;

    public decimal CalculateFees(IReadOnlyList<Bag> bags)
    {
        decimal fee = 0m;

        for (int i = 0; i < bags.Count; i++)
        {
            // The first bag (index 0) is free; everything after it is chargeable.
            if (i > 0)
            {
                fee += AdditionalBagFee;
            }
        }

        // Overweight surcharge.
        if (bags.Any(b => b.WeightKg > WeightLimitKg))
        {
            fee += OverweightFee;
        }

        return fee;
    }
}
