namespace Hisob.Ledger.Tests;

// Specification for EntryValidator.Validate: the in-process guard before the database check.
public sealed class EntryValidatorSpec
{
    private const string Todo = "TODO: implement EntryValidator.Validate";

    private static readonly TenantId Tenant = new(Guid.CreateVersion7());
    private static readonly AccountId Cash = new(Guid.CreateVersion7());
    private static readonly AccountId Revenue = new(Guid.CreateVersion7());

    private static PostEntry Entry(params PostingLine[] lines) =>
        new(Tenant, "sale-0001", new DateOnly(2026, 12, 22), "Sale", lines);

    private static PostingLine Line(AccountId account, decimal amount, Currency? currency = null) =>
        new(account, new Money(amount, currency ?? Currency.TJS));

    [Fact(Skip = Todo)]
    public void Accepts_balanced_entry()
    {
        var exception = Record.Exception(() =>
            EntryValidator.Validate(Entry(Line(Cash, 100m), Line(Revenue, -100m))));

        Assert.Null(exception);
    }

    [Fact(Skip = Todo)]
    public void Rejects_unbalanced_entry()
    {
        Assert.Throws<UnbalancedEntryException>(() =>
            EntryValidator.Validate(Entry(Line(Cash, 100m), Line(Revenue, -99.99m))));
    }

    [Fact(Skip = Todo)]
    public void Rejects_single_line()
    {
        Assert.Throws<UnbalancedEntryException>(() =>
            EntryValidator.Validate(Entry(Line(Cash, 0m))));
    }

    [Fact(Skip = Todo)]
    public void Rejects_zero_line()
    {
        Assert.Throws<ArgumentException>(() =>
            EntryValidator.Validate(Entry(Line(Cash, 100m), Line(Revenue, -100m), Line(Revenue, 0m))));
    }

    [Fact(Skip = Todo)]
    public void Rejects_mixed_currencies()
    {
        Assert.Throws<CurrencyMismatchException>(() =>
            EntryValidator.Validate(Entry(Line(Cash, 100m), Line(Revenue, -100m, Currency.USD))));
    }

    [Theory(Skip = Todo)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rejects_blank_idempotency_key(string key)
    {
        var entry = Entry(Line(Cash, 100m), Line(Revenue, -100m)) with { IdempotencyKey = key };

        Assert.Throws<ArgumentException>(() => EntryValidator.Validate(entry));
    }
}
