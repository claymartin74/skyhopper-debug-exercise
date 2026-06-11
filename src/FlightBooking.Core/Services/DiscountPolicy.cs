using FlightBooking.Core.Models;

namespace FlightBooking.Core.Services;

/// <summary>
/// Applies age-based discounts to a fare.
///
/// Rules:
///   * Infants (under 2)      fly free.
///   * Children (2 to 11)     get 25% off.
///   * Seniors (65 and older) get 10% off.
///   * Everyone else pays full fare.
/// </summary>
public class DiscountPolicy
{
    public decimal ApplyDiscount(decimal fare, Passenger passenger)
    {
        int age = passenger.Age;

        if (age < 2)
        {
            // Infants travel free.
            return 0m;
        }

        if (age >= 2 && age < 12)
        {
            // 25% child discount.
            return fare * 0.75m;
        }

        if (age > 65)
        {
            // 10% senior discount.
            return fare * 0.90m;
        }

        return fare;
    }
}
