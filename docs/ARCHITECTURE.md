# Architecture

## InventoryCore prototype

Interactive server-rendered Blazor components handle the UI. Each gateway operation opens its own EF Core context because a Blazor circuit can survive several requests. The inventory service validates writes, and the initial versioned migration creates the SQLite schema.

`Products` stores the normalized unique SKU, metadata, integer price in cents, and current balance. `Movements` stores signed quantity, post-transaction balance, business date, reference, notes, and a snapshot of the product name and SKU. A restrictive foreign key keeps historical rows tied to their product. Editing leaves the stock untouched. Archiving keeps the SKU reserved and removes the product from active inventory totals.

A stock movement conditionally updates an active product in SQL. The withdrawal predicate checks available stock as part of the update, and the deposit predicate guards the upper integer bound. A successful update and the ledger insertion commit in one transaction. If the ledger insertion fails, the balance update rolls back. The business date controls history display order. The stored balance reflects posting order, so backdated entries can appear out of that sequence.

## Boundaries and decisions

Start with the smallest deployable design that meets functional and operational needs. Separate presentation and transport, business rules, and persistence as those responsibilities emerge. Keep dependencies explicit and introduce interfaces at meaningful substitution or integration points. Record consequential decisions with context, feasible options, rationale, and the conditions that would trigger reconsideration.

## API design

Define request, response, and error contracts around caller needs. Validate requests at the boundary and enforce authorization where data or operations are accessed. Use consistent status codes, predictable errors, bounded collection results, and stable pagination where applicable. Consider retry safety and idempotency for mutations. Document compatibility expectations and verify contracts with tests.

## Data and migrations

Model integrity with appropriate keys, constraints, and transactions. Choose indexes from observed query patterns. Keep migrations versioned and review generated SQL or equivalent changes. Verify migrations against both a fresh database and a representative sanitized copy of the previous schema and data. Consider concurrent clients during rollout and preserve compatibility where a staged rollout requires it. Plan recovery before irreversible schema or data changes. Destructive operations require approval.
