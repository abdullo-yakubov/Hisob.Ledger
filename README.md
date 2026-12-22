# Hisob.Ledger

Double-entry ledger core for .NET 10 and PostgreSQL 18.
Money is never lost, duplicated or silently edited, and the database enforces this, not only the C# code.

> Status: **0.1.0-alpha, work in progress.** The scaffold is done; the core is being implemented test by test.

## Invariants

| # | Rule | Enforced by |
|---|------|-------------|
| 1 | Every entry has ≥ 2 postings and their sum is exactly 0 | `EntryValidator` + deferred constraint trigger |
| 2 | The journal is append-only; mistakes are fixed by reversal | `BEFORE UPDATE/DELETE` triggers, `UNIQUE (reverses_id)` |
| 3 | One idempotency key produces exactly one entry | `PRIMARY KEY (tenant_id, key)` + request hash |
| 4 | A balance always equals the sum of its postings | row lock in `account_id` order + nightly audit |
| 5 | A tenant never sees another tenant's data | PostgreSQL row-level security |

Amounts are `decimal` / `numeric(18,2)` plus a 3-letter currency. Sign convention: `+` debit, `−` credit.

## Usage

```csharp
await using var dataSource = NpgsqlDataSource.Create(connectionString);
await LedgerSchema.ApplyAsync(dataSource);

ILedger ledger = new PostgresLedger(dataSource);

var result = await ledger.PostAsync(new PostEntry(
    Tenant: tenant,
    IdempotencyKey: "sale-2026-12-22-0001",
    BusinessDate: new DateOnly(2026, 12, 22),
    Description: "Cash sale",
    Lines:
    [
        new PostingLine(cash,    new Money( 250.00m, Currency.TJS)),
        new PostingLine(revenue, new Money(-250.00m, Currency.TJS)),
    ]));
```

## Structure

```
src/
  Hisob.Ledger/              core: Money, Currency, commands, ILedger, validation (no dependencies)
  Hisob.Ledger.PostgreSql/   Npgsql storage, explicit SQL, embedded migrations (Schema/*.sql)
tests/
  Hisob.Ledger.Tests/              unit tests and specifications
  Hisob.Ledger.IntegrationTests/   real PostgreSQL 18 via Testcontainers
```

No ORM: every statement that touches money is visible SQL.

## Build and test

Requirements: .NET SDK 10, Docker (for integration tests).

```bash
dotnet build
dotnet test
```

Local database for experiments: `docker compose up -d` (PostgreSQL 18 on port 5433).

## Roadmap

See [docs/TASKS.md](docs/TASKS.md).

## License

MIT
