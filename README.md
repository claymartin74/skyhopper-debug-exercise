# SkyHopper Airlines – Booking Engine (Debugging Exercise)

Welcome, and thanks for taking the time! This is a small .NET 9 console app that
prices airline bookings for the fictional **SkyHopper Airlines**. It is a
deliberately bite-sized codebase: a `Core` class library with the business
logic, a `Cli` console app that prints a sample booking, and an xUnit test
project.

**The code currently has several bugs.** Some are caught by failing unit tests;
a few are not. Your job is to find and fix them so the app behaves according to
the business rules below.

> We care far more about **how you approach the problem** than about raw speed.
> Please think out loud as you go — how you reproduce an issue, how you decide
> where to look, how you confirm a fix. There are no trick questions.

---

## Prerequisites

- [.NET SDK 9.0](https://dotnet.microsoft.com/download/dotnet/9.0) (run `dotnet --version` to check)
- Any editor you like (Visual Studio, VS Code + C# Dev Kit, Rider, etc.)

## Getting started

```bash
# from the repository root
dotnet build                       # compile everything
dotnet test                        # run the unit tests
dotnet run --project src/FlightBooking.Cli   # run the sample booking
```

## Project layout

```
src/
  FlightBooking.Core/    Business logic — most bugs live here
    Models/              Plain data types (Segment, Itinerary, Passenger, ...)
    Services/            Calculators and the BookingService that ties them together
  FlightBooking.Cli/     Console app that prints one sample booking
tests/
  FlightBooking.Tests/   xUnit tests
```

---

## Business rules (the spec)

These rules define "correct." A bug is anywhere the code disagrees with them.

### 1. Base fare (`FareCalculator`)
- The base fare is the **sum of every segment's fare**.
- Add a **$25 connection fee for each connection**. A connection is a stop
  *between* two consecutive segments, so an itinerary with `N` segments has
  `N − 1` connections. A non-stop (one segment) has **no** connection fee.

### 2. Passenger discounts (`DiscountPolicy`)
Applied to the base fare, based on the passenger's age:
- **Infant** (under 2): flies **free**.
- **Child** (2 to 11 inclusive): **25% off**.
- **Senior** (**65 and older**): **10% off**.
- Everyone else pays full fare.

### 3. Baggage fees (`BaggageCalculator`)
- The **first checked bag is free**.
- **Each additional bag** costs a flat **$40**.
- **Every bag over 23 kg** adds a **$75 overweight surcharge** — charged
  **per overweight bag**. (A bag at exactly 23 kg is *not* overweight.)

### 4. Connections (`ConnectionValidator`)
- A connection is valid when there are **at least 45 minutes** between the
  arriving flight **landing** and the next flight **departing**.

### 5. Loyalty points (`LoyaltyProgram`)
- Members earn **1 point per mile flown**, multiplied by their tier rate:
  - Standard: **1.0×**
  - Silver: **1.5×**
  - Gold: **2.0×**
- Points are whole numbers (drop any fraction).

### 6. Booking summary (`Cli`)
- Running the app prints one sample booking. The **route** should read from the
  origin through every stop to the **final destination** (e.g. `JFK -> ORD -> LAX`),
  and every figure should match the rules above.

---

## Your task

1. Get the project building and the tests running.
2. **Find and fix every bug** so that:
   - all unit tests pass, **and**
   - the console output is correct per the rules above.
3. Keep your fixes **small and targeted** — there's no need to restructure the
   codebase. Treat it as a maintenance change to existing code.

A couple of tips:
- `dotnet test` is your friend, but **not every bug has a failing test**. Reading
  the code and running the app matter too.
- If you spot something that looks off but isn't covered by a test, call it out —
  adding a test for it is welcome.

Good luck, and have fun!
