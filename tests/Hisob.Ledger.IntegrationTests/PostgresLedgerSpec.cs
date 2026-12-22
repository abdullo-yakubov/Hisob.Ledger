using Hisob.Ledger.PostgreSql;

namespace Hisob.Ledger.IntegrationTests;

// Specification for PostgresLedger. The last test is the one to show in an interview.
public sealed class PostgresLedgerSpec(PostgresFixture db)
{
    private const string Todo = "TODO: implement PostgresLedger";

    private readonly ILedger _ledger = new PostgresLedger(db.DataSource);

    private static Money Tjs(decimal amount) => new(amount, Currency.TJS);

    private static PostEntry Sale(TenantId tenant, AccountId cash, AccountId revenue, decimal amount, string key) =>
        new(tenant, key, new DateOnly(2026, 12, 22), "Sale",
            [new PostingLine(cash, Tjs(amount)), new PostingLine(revenue, Tjs(-amount))]);

    private async Task<(TenantId Tenant, AccountId Cash, AccountId Revenue)> NewBookAsync()
    {
        var tenant = new TenantId(Guid.CreateVersion7());
        return (tenant,
            await db.CreateAccountAsync(tenant, "1000"),
            await db.CreateAccountAsync(tenant, "4000", "income"));
    }

    [Fact(Skip = Todo)]
    public async Task Posting_updates_both_balances()
    {
        var ct = TestContext.Current.CancellationToken;
        var (tenant, cash, revenue) = await NewBookAsync();

        var result = await _ledger.PostAsync(Sale(tenant, cash, revenue, 250m, "s-1"), ct);

        Assert.False(result.IsReplay);
        Assert.Equal(Tjs(250m), await _ledger.GetBalanceAsync(tenant, cash, ct));
        Assert.Equal(Tjs(-250m), await _ledger.GetBalanceAsync(tenant, revenue, ct));
    }

    [Fact(Skip = Todo)]
    public async Task Same_key_same_body_is_replayed_not_duplicated()
    {
        var ct = TestContext.Current.CancellationToken;
        var (tenant, cash, revenue) = await NewBookAsync();
        var command = Sale(tenant, cash, revenue, 100m, "s-1");

        var first = await _ledger.PostAsync(command, ct);
        var second = await _ledger.PostAsync(command, ct);

        Assert.True(second.IsReplay);
        Assert.Equal(first.Entry, second.Entry);
        Assert.Equal(Tjs(100m), await _ledger.GetBalanceAsync(tenant, cash, ct));
    }

    [Fact(Skip = Todo)]
    public async Task Same_key_different_body_is_a_conflict()
    {
        var ct = TestContext.Current.CancellationToken;
        var (tenant, cash, revenue) = await NewBookAsync();

        await _ledger.PostAsync(Sale(tenant, cash, revenue, 100m, "s-1"), ct);

        await Assert.ThrowsAsync<IdempotencyConflictException>(
            () => _ledger.PostAsync(Sale(tenant, cash, revenue, 999m, "s-1"), ct));
    }

    [Fact(Skip = Todo)]
    public async Task Reversal_restores_balances_and_happens_once()
    {
        var ct = TestContext.Current.CancellationToken;
        var (tenant, cash, revenue) = await NewBookAsync();
        var sale = await _ledger.PostAsync(Sale(tenant, cash, revenue, 100m, "s-1"), ct);

        await _ledger.ReverseAsync(tenant, sale.Entry, "mistake", "r-1", ct);

        Assert.Equal(Tjs(0m), await _ledger.GetBalanceAsync(tenant, cash, ct));
        await Assert.ThrowsAsync<EntryAlreadyReversedException>(
            () => _ledger.ReverseAsync(tenant, sale.Entry, "again", "r-2", ct));
    }

    [Fact(Skip = Todo)]
    public async Task Fifty_parallel_posts_produce_exact_balance()
    {
        var ct = TestContext.Current.CancellationToken;
        var (tenant, cash, revenue) = await NewBookAsync();

        await Task.WhenAll(Enumerable.Range(1, 50).Select(i =>
            _ledger.PostAsync(Sale(tenant, cash, revenue, 10.01m, $"p-{i}"), ct)));

        Assert.Equal(Tjs(500.50m), await _ledger.GetBalanceAsync(tenant, cash, ct));
        Assert.Equal(Tjs(-500.50m), await _ledger.GetBalanceAsync(tenant, revenue, ct));
    }
}
