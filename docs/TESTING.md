# Testing

Trace tests to acceptance criteria and risk. Use Red-Green-Refactor where practical. Confirm the new test fails for the expected reason, implement the smallest correct change, and rerun while refactoring. For a defect, prefer a regression test that reproduces the observed failure.

| Level | Verify |
| --- | --- |
| Unit | Business rules, boundary cases, and expected failures in isolation |
| Integration | Real boundaries such as API contracts, database constraints, migrations, and authorization |
| End to end | Critical user journeys against the locally running app using Playwright MCP for browser flows |

Use controlled fixtures and isolated test state. Cover relevant error paths and permission boundaries. Prefer role- and label-based selectors and observable UI states. For UI work, check keyboard navigation, focus, form feedback, and layout at representative viewport sizes. Inspect performance when acceptance criteria or observed behavior warrant it.

Run affected checks and capture commands, scope, and outcomes. Place sanitized screenshots under `artifacts/screenshots/` and test reports under `artifacts/test-results/`. Resolve artifact paths inside the workspace before capture. Identify checks that failed, were skipped, or could not run, and report a preview URL only after confirming it responds.

## Phase 3 evidence

- Release build succeeded with zero warnings and errors. See `artifacts/test-results/phase3-build.txt`.
- All 11 xUnit cases passed with zero skips against isolated SQLite files. The tests cover fresh migration and persistence, SKU uniqueness, validation, stock boundaries, rollback during ledger insertion, concurrent withdrawal, valuation, and archive history. See `artifacts/test-results/phase3.trx`.
- The creation test ran and failed against the service stub before implementation. The earlier suite-wide failure occurred in migration setup. See the [session handoff](SESSION-HANDOFF.md) for that distinction.
- Playwright MCP passed 16 checks against an isolated synthetic database, including the inventory workflows and layout at 1440 × 1000 and 390 × 844. See `artifacts/test-results/phase3-playwright.txt`.
