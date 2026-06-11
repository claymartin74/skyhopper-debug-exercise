namespace FlightBooking.Core.Models;

/// <summary>
/// A single checked bag, identified by its weight.
/// </summary>
public class Bag
{
    public decimal WeightKg { get; }

    public Bag(decimal weightKg)
    {
        WeightKg = weightKg;
    }
}
