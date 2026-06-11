namespace FlightBooking.Core.Models;

/// <summary>
/// A traveller on a booking.
/// </summary>
public class Passenger
{
    public string Name { get; }
    public int Age { get; }
    public LoyaltyTier Tier { get; }
    public IReadOnlyList<Bag> CheckedBags { get; }

    public Passenger(string name, int age, LoyaltyTier tier, IReadOnlyList<Bag>? checkedBags = null)
    {
        Name = name;
        Age = age;
        Tier = tier;
        CheckedBags = checkedBags ?? new List<Bag>();
    }
}
