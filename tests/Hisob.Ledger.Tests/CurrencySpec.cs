namespace Hisob.Ledger.Tests;

// Specification for Currency.From. Remove Skip one test at a time, make it green, repeat.
public sealed class CurrencySpec
{
    private const string Todo = "TODO: implement Currency.From";

    [Theory(Skip = Todo)]
    [InlineData("TJS")]
    [InlineData("USD")]
    [InlineData("RUB")]
    public void Accepts_three_uppercase_letters(string code)
    {
        Assert.Equal(code, Currency.From(code).Code);
    }

    [Theory(Skip = Todo)]
    [InlineData("")]
    [InlineData("tjs")]
    [InlineData("TJ")]
    [InlineData("TJSS")]
    [InlineData("T1S")]
    [InlineData(" TJS")]
    public void Rejects_invalid_codes(string code)
    {
        Assert.Throws<ArgumentException>(() => Currency.From(code));
    }

    [Fact(Skip = Todo)]
    public void Same_code_means_equal_currencies()
    {
        Assert.Equal(Currency.TJS, Currency.From("TJS"));
    }
}
