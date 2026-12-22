namespace Hisob.Ledger.Tests;

// Specification for Money arithmetic.
public sealed class MoneySpec
{
    private const string Todo = "TODO: implement Money operators";

    private static Money Tjs(decimal amount) => new(amount, Currency.TJS);

    [Fact(Skip = Todo)]
    public void Adds_same_currency()
    {
        Assert.Equal(Tjs(150.25m), Tjs(100.00m) + Tjs(50.25m));
    }

    [Fact(Skip = Todo)]
    public void Subtracts_same_currency()
    {
        Assert.Equal(Tjs(-0.01m), Tjs(0.99m) - Tjs(1.00m));
    }

    [Fact(Skip = Todo)]
    public void Unary_minus_swaps_debit_and_credit()
    {
        Assert.Equal(Tjs(-42.10m), -Tjs(42.10m));
    }

    [Fact(Skip = Todo)]
    public void Refuses_to_mix_currencies()
    {
        Assert.Throws<CurrencyMismatchException>(() => Tjs(1m) + new Money(1m, Currency.USD));
    }

    [Fact(Skip = Todo)]
    public void Rejects_more_than_two_decimals_instead_of_rounding()
    {
        Assert.Throws<ArgumentException>(() => Tjs(0.001m) + Tjs(1m));
    }

    [Fact(Skip = Todo)]
    public void Has_no_floating_point_drift()
    {
        var sum = Money.Zero(Currency.TJS);
        for (var i = 0; i < 10; i++)
        {
            sum += Tjs(0.10m);
        }

        Assert.Equal(Tjs(1.00m), sum);
    }
}
