using FlightBooking.Core.Models;
using FlightBooking.Core.Services;
using Xunit;

namespace FlightBooking.Tests;

public class BaggageCalculatorTests
{
    private readonly BaggageCalculator _calculator = new();

    private static Bag[] Bags(params decimal[] weights) =>
        weights.Select(w => new Bag(w)).ToArray();

    [Fact]
    public void NoBags_NoFee()
    {
        Assert.Equal(0m, _calculator.CalculateFees(Bags()));
    }

    [Fact]
    public void FirstBag_IsFree()
    {
        Assert.Equal(0m, _calculator.CalculateFees(Bags(20m)));
    }

    [Fact]
    public void SecondBag_CostsFortyDollars()
    {
        Assert.Equal(40m, _calculator.CalculateFees(Bags(20m, 20m)));
    }

    [Fact]
    public void ThirdBag_AddsAnotherFortyDollars()
    {
        Assert.Equal(80m, _calculator.CalculateFees(Bags(20m, 20m, 20m)));
    }

    [Fact]
    public void BagAtTheWeightLimit_IsNotOverweight()
    {
        // 23kg is the limit, so a single 23kg bag is free.
        Assert.Equal(0m, _calculator.CalculateFees(Bags(23m)));
    }

    [Fact]
    public void OneOverweightBag_AddsOneSurcharge()
    {
        // First bag free + $75 overweight surcharge.
        Assert.Equal(75m, _calculator.CalculateFees(Bags(30m)));
    }

    [Fact]
    public void TwoOverweightBags_AddASurchargeEach()
    {
        // First bag free, second bag +$40, plus a $75 surcharge for EACH overweight bag.
        Assert.Equal(40m + 75m + 75m, _calculator.CalculateFees(Bags(30m, 30m)));
    }
}
