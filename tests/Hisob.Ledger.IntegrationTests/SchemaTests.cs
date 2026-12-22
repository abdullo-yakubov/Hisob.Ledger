using Hisob.Ledger.PostgreSql;

namespace Hisob.Ledger.IntegrationTests;

/// <summary>Real, passing tests for the infrastructure that is already implemented.</summary>
public sealed class SchemaTests(PostgresFixture db)
{
    [Theory]
    [InlineData("accounts")]
    [InlineData("entries")]
    [InlineData("postings")]
    [InlineData("account_balances")]
    [InlineData("idempotency_keys")]
    [InlineData("schema_migrations")]
    public async Task Table_exists(string table)
    {
        await using var command = db.DataSource.CreateCommand(
            "SELECT to_regclass('ledger.' || $1) IS NOT NULL");
        command.Parameters.AddWithValue(table);

        var exists = (bool)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;

        Assert.True(exists);
    }

    [Fact]
    public async Task Applying_schema_twice_is_a_no_op()
    {
        await LedgerSchema.ApplyAsync(db.DataSource, TestContext.Current.CancellationToken);

        await using var command = db.DataSource.CreateCommand("SELECT count(*) FROM ledger.schema_migrations");
        var applied = (long)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;

        Assert.Equal(LedgerSchema.LoadScripts().Count, applied);
    }

    [Fact]
    public async Task Money_columns_are_fixed_precision()
    {
        await using var command = db.DataSource.CreateCommand("""
            SELECT format_type(atttypid, atttypmod)
            FROM pg_attribute
            WHERE attrelid = 'ledger.postings'::regclass AND attname = 'amount'
            """);

        var type = (string)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;

        Assert.Equal("numeric(18,2)", type);
    }
}
