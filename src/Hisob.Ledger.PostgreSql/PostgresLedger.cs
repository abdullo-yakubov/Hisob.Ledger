using Npgsql;

namespace Hisob.Ledger.PostgreSql;

/// <summary>PostgreSQL implementation of <see cref="ILedger"/>.</summary>
public sealed class PostgresLedger(NpgsqlDataSource dataSource) : ILedger
{
    private readonly NpgsqlDataSource _dataSource = dataSource ?? throw new ArgumentNullException(nameof(dataSource));

    /// <inheritdoc />
    public Task<PostResult> PostAsync(PostEntry command, CancellationToken cancellationToken = default)
    {
        // TODO(you): the heart of the library. Spec: tests/Hisob.Ledger.IntegrationTests/PostgresLedgerSpec.cs
        //  0. EntryValidator.Validate(command).
        //  1. BEGIN; SET LOCAL app.tenant_id = '<tenant>' (use set_config('app.tenant_id', $1, true)).
        //  2. INSERT INTO ledger.idempotency_keys ... ON CONFLICT DO NOTHING
        //     - conflict + same request_hash  -> return existing entry, IsReplay = true;
        //     - conflict + other request_hash -> throw IdempotencyConflictException.
        //     (Think: what happens when two identical requests arrive at the same moment?)
        //  3. INSERT entry + postings (one round trip: NpgsqlBatch).
        //  4. Lock balances in account_id order (SELECT ... FOR UPDATE) to avoid deadlocks,
        //     then UPDATE balance = balance + delta, version = version + 1.
        //  5. COMMIT. The deferred trigger re-checks SUM(amount) = 0 here.
        _ = _dataSource;
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public Task<EntryId> ReverseAsync(
        TenantId tenant,
        EntryId original,
        string reason,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        // TODO(you): load original postings, post the same lines with negated amounts,
        // set reverses_id = original. The UNIQUE(reverses_id) constraint protects from double reversal:
        // translate unique_violation (SQLSTATE 23505) into EntryAlreadyReversedException.
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public Task<Money> GetBalanceAsync(TenantId tenant, AccountId account, CancellationToken cancellationToken = default)
    {
        // TODO(you): read ledger.account_balances (O(1)), not SUM(postings).
        // The nightly audit compares both вЂ” see BalanceAuditSpec.
        throw new NotImplementedException();
    }
}
