# Tasks

Workflow for each task: remove `Skip` from one spec → run it (red) → implement → green → commit.
Specs are already written; the implementation is yours. Keep commits small: the history is part of the portfolio.

## Stage 1 — core (no database)

- [ ] `Currency.From` — `tests/Hisob.Ledger.Tests/CurrencySpec.cs`
- [ ] `Money` operators `+`, `-`, unary `-` — `MoneySpec.cs`
- [ ] `EntryValidator.Validate` — `EntryValidatorSpec.cs`
- [ ] Optional: property-based test with FsCheck — "any balanced entry stays balanced after reversal"

## Stage 2 — the database defends itself

- [ ] `Schema/002_invariants.sql`: deferred trigger `SUM(amount) = 0` — `DatabaseInvariantsSpec`
- [ ] Append-only triggers on `entries` and `postings`
- [ ] Row-level security + non-superuser role in `PostgresFixture`

## Stage 3 — PostgresLedger

- [ ] `GetBalanceAsync`
- [ ] `PostAsync` without idempotency — `Posting_updates_both_balances`
- [ ] Idempotency: replay and conflict, including two identical requests at the same moment
- [ ] `ReverseAsync`, map SQLSTATE 23505 to `EntryAlreadyReversedException`
- [ ] `Fifty_parallel_posts_produce_exact_balance` — explain in README why no deadlocks occur

## Stage 4 — show it

- [ ] Nightly audit query: `account_balances` vs `SUM(postings)`
- [ ] Benchmark (BenchmarkDotNet or NBomber): posts per second on a laptop, numbers in README
- [ ] `docs/DECISIONS.md`: why no ORM, why balances table, why `numeric(18,2)`
- [ ] Publish `0.1.0` to NuGet, use it from Hisob (the product)
