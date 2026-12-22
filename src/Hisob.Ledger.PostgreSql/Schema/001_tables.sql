-- Hisob.Ledger: base tables.
-- Applied in file-name order by LedgerSchema.ApplyAsync and recorded in ledger.schema_migrations.
-- Money: numeric(18,2) + char(3). Never float.

CREATE SCHEMA IF NOT EXISTS ledger;

CREATE TABLE ledger.accounts (
    id          uuid        PRIMARY KEY DEFAULT uuidv7(),
    tenant_id   uuid        NOT NULL,
    code        text        NOT NULL,
    name        text        NOT NULL,
    type        text        NOT NULL CHECK (type IN ('asset', 'liability', 'equity', 'income', 'expense')),
    currency    char(3)     NOT NULL CHECK (currency ~ '^[A-Z]{3}$'),
    created_at  timestamptz NOT NULL DEFAULT now(),
    UNIQUE (tenant_id, code)
);

CREATE TABLE ledger.entries (
    id              uuid        PRIMARY KEY DEFAULT uuidv7(),
    tenant_id       uuid        NOT NULL,
    business_date   date        NOT NULL,
    description     text        NOT NULL CHECK (length(description) > 0),
    reverses_id     uuid        NULL UNIQUE REFERENCES ledger.entries (id),  -- an entry can be reversed only once
    created_at      timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_entries_tenant_date ON ledger.entries (tenant_id, business_date);

CREATE TABLE ledger.postings (
    id          uuid          PRIMARY KEY DEFAULT uuidv7(),
    tenant_id   uuid          NOT NULL,
    entry_id    uuid          NOT NULL REFERENCES ledger.entries (id),
    account_id  uuid          NOT NULL REFERENCES ledger.accounts (id),
    amount      numeric(18,2) NOT NULL CHECK (amount <> 0),  -- + debit, - credit
    currency    char(3)       NOT NULL
);
CREATE INDEX ix_postings_entry   ON ledger.postings (entry_id);
CREATE INDEX ix_postings_account ON ledger.postings (account_id);

CREATE TABLE ledger.account_balances (
    account_id  uuid          PRIMARY KEY REFERENCES ledger.accounts (id),
    tenant_id   uuid          NOT NULL,
    balance     numeric(18,2) NOT NULL DEFAULT 0,
    version     bigint        NOT NULL DEFAULT 0
);

CREATE TABLE ledger.idempotency_keys (
    tenant_id     uuid        NOT NULL,
    key           text        NOT NULL CHECK (length(key) BETWEEN 1 AND 200),
    request_hash  bytea       NOT NULL,   -- same key + different body => IdempotencyConflictException
    entry_id      uuid        NOT NULL REFERENCES ledger.entries (id),
    created_at    timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY (tenant_id, key)
);
