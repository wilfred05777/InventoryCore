# InventoryCore v0.1.0 verification

Date: 11 December 2026  
Environment: local development  
Preview: [http://127.0.0.1:5189/](http://127.0.0.1:5189/)

## Owner-reported acceptance testing

The project owner reported PASS for all ten manual criteria. These results are separate from the independent checks below.

| Criterion | Owner result |
| --- | --- |
| Dashboard accessibility | PASS |
| Product navigation | PASS |
| Product creation | PASS |
| Product modification | PASS |
| Incoming stock movement | PASS |
| Outgoing stock movement | PASS |
| Insufficient stock validation | PASS |
| Dashboard totals recalculation | PASS |
| Reports accessibility | PASS |
| Database persistence after browser refresh | PASS |

## Independent verification

- Release build succeeded with zero warnings and errors. The complete xUnit suite passed 11 of 11 cases.
- Playwright MCP passed 21 checks on an isolated synthetic SQLite database on port 5192. It exercised product creation, editing, search and filtering, duplicate rejection, archive and history retention, stock-in and stock-out, rejection without a ledger entry, totals and reports, refresh persistence, and desktop and mobile layouts. An additional process restart check used the same test database.
- The browser scenario added 5 units and withdrew 2. It verified a balance of 3, low-stock status at threshold 3, and a value of $37.50 at $12.50 per unit. Dashboard totals moved from 7 products, 495 units, 2 low-stock products and $4,986.20 to 8 products, 498 units, 3 low-stock products and $5,023.70 before archival.
- The live preview returned HTTP 200 for the page, both CSS assets and Blazor JavaScript, and connected to `/_blazor` over WebSocket. The successful preview and workflow captures recorded zero browser console errors, failed requests or HTTP errors.
- Read-only SQLite checks on the preview and test databases returned `integrity_check=ok`, zero foreign-key violations, the expected migration ID, a unique SKU index, the restrictive movement foreign key, and zero product-balance mismatches against the movement ledger. The xUnit fixture migrates new SQLite files using the EF model and snapshot.

Evidence is local and Git-ignored. See `artifacts/test-results/phase3-final-build.txt`, `phase3-final.trx`, `phase3-final-playwright.json`, `phase3-final-sqlite.txt`, and `phase3-final-dependencies.txt` under the test-results directory. Screenshots are under `artifacts/screenshots/` with the prefix `phase3-final-`.

## Earlier port 5190 issue

The initial Release launch ran from build output in the Production environment. ASP.NET Core served the page and the main stylesheet, but the SDK-generated scoped stylesheet and Blazor JavaScript returned HTTP 500. The static web assets manifest was inactive, so asset lookups fell back to source `wwwroot`, which lacks those generated files. The page could appear partially styled, and Blazor controls could not become interactive. [Program.cs](../src/InventoryCore/Program.cs) now calls `UseStaticWebAssets()` explicitly for this local run configuration. Port 5190 itself did not cause the failure.

## Security and maintainability review

- The app binds to IPv4 loopback. Host filtering, antiforgery, server-side validation, Razor encoding, and parameterized EF statements protect the supported local workflows. A basic credential-pattern scan found no matches in version-control candidates.
- NuGet reported no vulnerable packages for either project, including transitive dependencies, from the configured advisory sources. This is a point-in-time package check.
- Shared deployment requires authentication, role-based authorization, TLS, durable protected keys, and backup and recovery procedures. On the managed machine, data-protection keys are ephemeral, so reload open browser tabs after restarting.
- A scoped stylesheet contains template rules for a `blazor-error-ui` element that the current layout does not render. This unused CSS is minor cleanup. The gateway and service have distinct responsibilities, and the shared table components already handle catalog and history rendering.

## Release proposal

Proposed commit subject `Release InventoryCore v0.1.0`. Proposed annotated tag `v0.1.0` on that commit. Include application and test source, solution, SDK pin, package locks, ignore rules and Phase 3 documentation. Keep databases, package caches, build outputs and verification artifacts local. Commit and tag require owner approval.
