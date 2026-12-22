namespace Hisob.Ledger;

/// <summary>
/// Append-only double-entry ledger.
/// <list type="number">
/// <item>Every entry is balanced: the sum of its postings is zero.</item>
/// <item>Entries are never updated or deleted; mistakes are fixed by a reversal entry.</item>
/// <item>Posting is idempotent by <see cref="PostEntry.IdempotencyKey"/>.</item>
/// <item>An account balance always equals the sum of its postings.</item>
/// <item>One tenant never sees another tenant's data.</item>
/// </list>
/// </summary>
public interface ILedger
{
    /// <exception cref="UnbalancedEntryException">Lines do not sum to zero or there are fewer than two.</exception>
    /// <exception cref="IdempotencyConflictException">Key reused with a different request body.</exception>
    Task<PostResult> PostAsync(PostEntry command, CancellationToken cancellationToken = default);

    /// <summary>Creates a mirror entry that cancels <paramref name="original"/>.</summary>
    /// <exception cref="EntryAlreadyReversedException">The entry has already been reversed.</exception>
    Task<EntryId> ReverseAsync(
        TenantId tenant,
        EntryId original,
        string reason,
        string idempotencyKey,
        CancellationToken cancellationToken = default);

    /// <summary>Current balance of an account (debit positive, credit negative).</summary>
    Task<Money> GetBalanceAsync(TenantId tenant, AccountId account, CancellationToken cancellationToken = default);
}
