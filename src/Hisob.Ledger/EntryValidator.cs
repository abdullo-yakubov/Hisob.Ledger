namespace Hisob.Ledger;

/// <summary>
/// Pure validation of a <see cref="PostEntry"/> before it touches the database.
/// The database enforces the same rules again (defense in depth).
/// </summary>
public static class EntryValidator
{
    /// <exception cref="UnbalancedEntryException"/>
    /// <exception cref="CurrencyMismatchException"/>
    /// <exception cref="ArgumentException">Empty idempotency key or description.</exception>
    public static void Validate(PostEntry command)
    {
        ArgumentNullException.ThrowIfNull(command);

        // TODO(you): your first task. Spec: tests/Hisob.Ledger.Tests/EntryValidatorSpec.cs
        //  1. IdempotencyKey and Description are not empty.
        //  2. At least two lines.
        //  3. No zero-amount lines.
        //  4. All lines use the same currency.
        //  5. Sum of amounts == 0.
        throw new NotImplementedException();
    }
}
