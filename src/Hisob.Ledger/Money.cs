namespace Hisob.Ledger;

/// <summary>
/// Amount of money in a single currency.
/// Positive amount = debit, negative amount = credit (signed convention).
/// </summary>
public readonly record struct Money(decimal Amount, Currency Currency)
{
    /// <summary>Smallest unit we store: 2 decimal places (diram, cent, kopek).</summary>
    public const int Scale = 2;

    /// <summary>Zero amount in the given currency.</summary>
    public static Money Zero(Currency currency) => new(0m, currency);

    /// <summary>True when the amount is exactly zero.</summary>
    public bool IsZero => Amount == 0m;

    // TODO(you): implement the operations below. Spec: tests/Hisob.Ledger.Tests/MoneySpec.cs
    //  - adding/subtracting different currencies must throw CurrencyMismatchException;
    //  - amounts with more than 2 decimal places must be rejected (do not round silently);
    //  - unary minus flips debit <-> credit.

    /// <summary>Sum of two amounts in the same currency.</summary>
    /// <exception cref="CurrencyMismatchException">Currencies differ.</exception>
    public static Money operator +(Money left, Money right) => throw new NotImplementedException();

    /// <summary>Difference of two amounts in the same currency.</summary>
    /// <exception cref="CurrencyMismatchException">Currencies differ.</exception>
    public static Money operator -(Money left, Money right) => throw new NotImplementedException();

    /// <summary>Same amount on the opposite side (debit ↔ credit).</summary>
    public static Money operator -(Money value) => throw new NotImplementedException();

    /// <inheritdoc />
    public override string ToString() => $"{Amount:0.00} {Currency}";
}
