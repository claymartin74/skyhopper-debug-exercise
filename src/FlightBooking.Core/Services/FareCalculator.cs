using FlightBooking.Core.Models;

namespace FlightBooking.Core.Services;

/// <summary>
/// Calculates the base ticket price for an itinerary, before any
/// passenger discounts or baggage fees are applied.
/// </summary>
public class FareCalculator
{
    /// <summary>Flat fee charged for each connection (a stop between two segments).</summary>
    public const decimal ConnectionFee = 25m;

    /// <summary>
    /// Base fare = the sum of every segment's fare, plus a <see cref="ConnectionFee"/>
    /// for each connection. A non-stop itinerary (one segment) has no connections.
    /// </summary>
    public decimal CalculateBaseFare(Itinerary itinerary)
    {
        decimal fare = 0m;
        foreach (var segment in itinerary.Segments)
        {
            fare += segment.BaseFare;
        }

        // A connection happens between two consecutive segments, so a journey with
        // N segments has N-1 connections.
        int connections = itinerary.Segments.Count;
        fare += connections * ConnectionFee;

        return fare;
    }
}
