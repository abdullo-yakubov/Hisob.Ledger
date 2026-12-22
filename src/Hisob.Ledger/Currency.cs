namespace Hisob.Ledger;

/// <summary>ISO 4217 currency code, e.g. TJS, USD, RUB.</summary>
public readonly record struct Currency
{
    /// <summary>Three uppercase Latin letters.</summary>
    public string Code { get; }

    private Currency(string code) => Code = code;

    /// <summary>Tajik somoni.</summary>
    public static Currency TJS { get; } = new("TJS");

    /// <summary>US dollar.</summary>
    public static Currency USD { get; } = new("USD");

    /// <summary>Russian rouble.</summary>
    public static Currency RUB { get; } = new("RUB");

    /// <summary>Creates a currency from an ISO 4217 code.</summary>
    /// <exception cref="ArgumentException">Code is not three uppercase Latin letters.</exception>
    public static Currency From(string code)
    {
        // TODO(you): validate exactly 3 uppercase A-Z letters, otherwise throw ArgumentException.
        // Spec: tests/Hisob.Ledger.Tests/CurrencySpec.cs
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public override string ToString() => Code;
}
