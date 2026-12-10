# Architecture

Phase 2 establishes design guidance. Stack, schema, interfaces, and deployment topology will follow approved application requirements.

## Boundaries and decisions

Start with the smallest deployable design that meets functional and operational needs. Separate presentation and transport, business rules, and persistence as those responsibilities emerge. Keep dependencies explicit and introduce interfaces at meaningful substitution or integration points. Record consequential decisions with context, feasible options, rationale, and the conditions that would trigger reconsideration.

## API design

Define request, response, and error contracts around caller needs. Validate requests at the boundary and enforce authorization where data or operations are accessed. Use consistent status codes, predictable errors, bounded collection results, and stable pagination where applicable. Consider retry safety and idempotency for mutations. Document compatibility expectations and verify contracts with tests.

## Data and migrations

Model integrity with appropriate keys, constraints, and transactions. Choose indexes from observed query patterns. Keep migrations versioned and review generated SQL or equivalent changes. Verify migrations against both a fresh database and a representative sanitized copy of the previous schema and data. Consider concurrent clients during rollout and preserve compatibility where a staged rollout requires it. Plan recovery before irreversible schema or data changes. Destructive operations require approval.
