using Npgsql;

namespace Hisob.Ledger.IntegrationTests;

// Specification for Schema/002_invariants.sql.
// These tests talk to the tables directly, bypassing C#: the database must defend itself.
public sealed class DatabaseInvariantsSpec(PostgresFixture db)
{
    private const string Todo = "TODO: write Schema/002_invariants.sql";

    [Fact(Skip = Todo)]
    public async Task Commit_fails_when_postings_do_not_sum_to_zero()
    {
        var ct = TestContext.Current.CancellationToken;
        var tenant = new TenantId(Guid.CreateVersion7());
        var cash = await db.CreateAccountAsync(tenant, "1000");
        var revenue = await db.CreateAccountAsync(tenant, "4000", "income");

        await using var connection = await db.DataSource.OpenConnectionAsync(ct);
        await using var tx = await connection.BeginTransactionAsync(ct);
        var entryId = await InsertEntryAsync(connection, tx, tenant, ct);
        await InsertPostingAsync(connection, tx, tenant, entryId, cash, 100m, ct);
        await InsertPostingAsync(connection, tx, tenant, entryId, revenue, -99m, ct);

        var error = await Assert.ThrowsAsync<PostgresException>(() => tx.CommitAsync(ct));
        Assert.Equal(PostgresErrorCodes.CheckViolation, error.SqlState); // or your own SQLSTATE
    }

    [Theory(Skip = Todo)]
    [InlineData("UPDATE ledger.postings SET amount = amount * 2")]
    [InlineData("DELETE FROM ledger.postings")]
    [InlineData("UPDATE ledger.entries SET description = 'edited'")]
    [InlineData("DELETE FROM ledger.entries")]
    public async Task Journal_is_append_only(string sql)
    {
        await using var command = db.DataSource.CreateCommand(sql);

        await Assert.ThrowsAsync<PostgresException>(
            () => command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken));
    }

    [Fact(Skip = Todo)]
    public Task Tenant_cannot_see_other_tenants_rows()
    {
        // TODO(you): needs the non-superuser data source from PostgresFixture.
        // Create accounts for tenants A and B, set app.tenant_id = A, SELECT * FROM ledger.accounts
        // and assert that only A's rows come back. Then try to INSERT a row with tenant_id = B: must fail.
        throw new NotImplementedException();
    }

    private static async Task<Guid> InsertEntryAsync(NpgsqlConnection c, NpgsqlTransaction tx, TenantId tenant, CancellationToken ct)
    {
        await using var command = new NpgsqlCommand(
            "INSERT INTO ledger.entries (tenant_id, business_date, description) VALUES ($1, current_date, 'spec') RETURNING id", c, tx);
        command.Parameters.AddWithValue(tenant.Value);
        return (Guid)(await command.ExecuteScalarAsync(ct))!;
    }

    private static async Task InsertPostingAsync(
        NpgsqlConnection c, NpgsqlTransaction tx, TenantId tenant, Guid entryId, AccountId account, decimal amount, CancellationToken ct)
    {
        await using var command = new NpgsqlCommand(
            "INSERT INTO ledger.postings (tenant_id, entry_id, account_id, amount, currency) VALUES ($1, $2, $3, $4, 'TJS')", c, tx);
        command.Parameters.AddWithValue(tenant.Value);
        command.Parameters.AddWithValue(entryId);
        command.Parameters.AddWithValue(account.Value);
        command.Parameters.AddWithValue(amount);
        await command.ExecuteNonQueryAsync(ct);
    }
}
