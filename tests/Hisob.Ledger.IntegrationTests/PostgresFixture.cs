using Hisob.Ledger.IntegrationTests;
using Hisob.Ledger.PostgreSql;
using Npgsql;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(PostgresFixture))]

namespace Hisob.Ledger.IntegrationTests;

/// <summary>
/// One real PostgreSQL 18 container per test run (requires Docker).
/// Tests stay independent by using a fresh tenant id each, not by recreating the database.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:18-alpine").Build();

    public NpgsqlDataSource DataSource { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
        DataSource = NpgsqlDataSource.Create(_container.GetConnectionString());
        await LedgerSchema.ApplyAsync(DataSource);

        // TODO(you, with RLS): the container user is a superuser and bypasses RLS.
        // Create a non-superuser role (e.g. ledger_app), grant it DML on ledger.*,
        // and expose a second data source for it so the isolation spec is meaningful.
    }

    public async ValueTask DisposeAsync()
    {
        if (DataSource is not null)
        {
            await DataSource.DisposeAsync();
        }

        await _container.DisposeAsync();
    }

    /// <summary>Creates an account with a zero balance row and returns its id.</summary>
    public async Task<AccountId> CreateAccountAsync(TenantId tenant, string code, string type = "asset", string currency = "TJS")
    {
        await using var command = DataSource.CreateCommand("""
            WITH account AS (
                INSERT INTO ledger.accounts (tenant_id, code, name, type, currency)
                VALUES ($1, $2, $2, $3, $4)
                RETURNING id, tenant_id
            )
            INSERT INTO ledger.account_balances (account_id, tenant_id)
            SELECT id, tenant_id FROM account
            RETURNING account_id
            """);
        command.Parameters.AddWithValue(tenant.Value);
        command.Parameters.AddWithValue(code);
        command.Parameters.AddWithValue(type);
        command.Parameters.AddWithValue(currency);

        var id = (Guid)(await command.ExecuteScalarAsync())!;
        return new AccountId(id);
    }
}
