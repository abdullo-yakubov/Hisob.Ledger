namespace Hisob.Ledger;

/// <summary>Base type for ledger rule violations (map to HTTP 409/422 in the API).</summary>
public abstract class LedgerException(string message) : Exception(message);

/// <summary>Entry has fewer than two lines or its lines do not sum to zero.</summary>
/// <param name="message">What exactly is unbalanced.</param>
public sealed class UnbalancedEntryException(string message) : LedgerException(message);

/// <summary>Two amounts in different currencies were combined.</summary>
/// <param name="expected">Currency of the left operand or of the entry.</param>
/// <param name="actual">Offending currency.</param>
public sealed class CurrencyMismatchException(Currency expected, Currency actual)
    : LedgerException($"Currency mismatch: expected {expected}, got {actual}.");

/// <summary>Idempotency key was already used with a different request.</summary>
/// <param name="key">The reused key.</param>
public sealed class IdempotencyConflictException(string key)
    : LedgerException($"Idempotency key '{key}' was already used with a different request.");

/// <summary>An entry can be reversed only once.</summary>
/// <param name="entry">The entry that already has a reversal.</param>
public sealed class EntryAlreadyReversedException(EntryId entry)
    : LedgerException($"Entry {entry.Value} has already been reversed.");
