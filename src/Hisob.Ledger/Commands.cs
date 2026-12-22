namespace Hisob.Ledger;

/// <summary>One line of a journal entry: money moved to/from an account.</summary>
public sealed record PostingLine(AccountId Account, Money Amount);

/// <summary>Request to record a business event.</summary>
/// <param name="Tenant">Books owner.</param>
/// <param name="IdempotencyKey">
/// Client-generated key. Repeating the same request with the same key must return the original entry
/// and must not post twice.
/// </param>
/// <param name="BusinessDate">Date the event happened (may differ from the moment it was recorded).</param>
/// <param name="Description">Human-readable reason, shown in the history.</param>
/// <param name="Lines">At least two lines; their amounts must sum to zero.</param>
public sealed record PostEntry(
    TenantId Tenant,
    string IdempotencyKey,
    DateOnly BusinessDate,
    string Description,
    IReadOnlyList<PostingLine> Lines);

/// <summary>Result of a successful post.</summary>
/// <param name="Entry">Created (or previously created, on idempotent replay) entry.</param>
/// <param name="IsReplay">True when the idempotency key was already used with the same request.</param>
public sealed record PostResult(EntryId Entry, bool IsReplay);
