using System.Globalization;
using FlightBooking.Core.Models;
using FlightBooking.Core.Services;

// A fixed sample booking that exercises the SkyHopper pricing engine.
// Run with:  dotnet run --project src/FlightBooking.Cli

var usd = CultureInfo.GetCultureInfo("en-US");

// JFK -> ORD -> LAX, connecting in Chicago.
var jfkToOrd = new Segment(
    origin: "JFK",
    destination: "ORD",
    departure: new DateTime(2026, 7, 1, 8, 0, 0),
    arrival: new DateTime(2026, 7, 1, 9, 30, 0),
    baseFare: 180m,
    distanceMiles: 740);

var ordToLax = new Segment(
    origin: "ORD",
    destination: "LAX",
    departure: new DateTime(2026, 7, 1, 10, 30, 0),
    arrival: new DateTime(2026, 7, 1, 13, 0, 0),
    baseFare: 220m,
    distanceMiles: 1745);

var itinerary = new Itinerary(new[] { jfkToOrd, ordToLax });

var passengers = new[]
{
    new Passenger("Alex Carter", 34, LoyaltyTier.Gold,
        new[] { new Bag(15m), new Bag(25m) }),
    new Passenger("Mia Chen", 8, LoyaltyTier.Silver,
        new[] { new Bag(20m) }),
    new Passenger("Sam Reyes", 67, LoyaltyTier.Standard),
};

var bookingService = new BookingService();
var result = bookingService.CreateBooking(itinerary, passengers);

// ----- Itinerary summary -----------------------------------------------------
Console.WriteLine("============================================");
Console.WriteLine("        SkyHopper Airlines - Booking        ");
Console.WriteLine("============================================");

// Build the route: each segment's origin, then the final destination.
var stops = itinerary.Segments.Select(s => s.Origin).ToList();
stops.Add(itinerary.Segments[itinerary.Segments.Count - 1].Origin);
Console.WriteLine($"Route:       {string.Join(" -> ", stops)}");
Console.WriteLine($"Distance:    {itinerary.TotalMiles:N0} miles");

// Connection check between the two segments.
var layoverMinutes = (ordToLax.Departure - jfkToOrd.Arrival).TotalMinutes;
var validator = new ConnectionValidator();
var connectionOk = validator.HasValidConnection(jfkToOrd, ordToLax);
Console.WriteLine($"Connection:  {jfkToOrd.Destination} - {layoverMinutes:N0} min layover ({(connectionOk ? "OK" : "TOO SHORT")})");
Console.WriteLine();

// ----- Passenger charges -----------------------------------------------------
Console.WriteLine("Passengers:");
foreach (var charge in result.Charges)
{
    var p = charge.Passenger;
    Console.WriteLine($"  {p.Name} (age {p.Age}, {p.Tier})");
    Console.WriteLine($"      Fare:    {charge.Fare.ToString("C2", usd)}");
    Console.WriteLine($"      Baggage: {charge.BaggageFees.ToString("C2", usd)}");
    Console.WriteLine($"      Points:  {charge.PointsEarned:N0}");
    Console.WriteLine($"      Total:   {charge.Total.ToString("C2", usd)}");
}

Console.WriteLine();
Console.WriteLine($"GRAND TOTAL: {result.GrandTotal.ToString("C2", usd)}");
Console.WriteLine("============================================");
