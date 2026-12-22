-- Hisob.Ledger: invariants enforced by the database itself.
--
-- TODO(you): write this file yourself. It is the part interviewers will ask about.
-- Specs: tests/Hisob.Ledger.IntegrationTests/DatabaseInvariantsSpec.cs
-- Reference design: идеи/01-hisob/docs/DATA_MODEL.md, section 3.
--
--  1. Deferred constraint trigger on ledger.postings:
--     at COMMIT, every entry has >= 2 postings and SUM(amount) = 0.
--  2. BEFORE UPDATE OR DELETE triggers on ledger.entries and ledger.postings
--     that raise an exception (append-only journal).
--  3. Row-level security on all ledger.* tables:
--     tenant_id = current_setting('app.tenant_id')::uuid, ENABLE + FORCE.
--
-- Until then this migration is intentionally a no-op so the schema can be applied.

SELECT 1;
