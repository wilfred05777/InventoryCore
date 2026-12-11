# Phase 3 acceptance criteria

The operator is a single user on a local workstation. Inventory uses whole units and USD with two decimal places. Active products contribute to totals and valuation. Low stock means the balance is at or below the threshold. Archived products retain their SKU, balance and movement history.

| Workflow | Acceptance criteria |
| --- | --- |
| Dashboard | Shows active product count, units in stock, low-stock count, valuation, category totals and recent movements. |
| Products | Create, view, edit, search by name or SKU, filter by category or status and archive. Duplicate SKUs are rejected even after archival. |
| Stock | Record positive quantities with direction, date, reference and optional notes. Reject unavailable stock and changes to archived products. Every successful movement and its balance change commit together. Concurrent requests cannot oversell. |
| Reports | Show current balances and valuations, low-stock products and movement history, including archived products. |
| Local experience | Start on loopback, use synthetic data, and verify core workflows and narrow and wide layouts with Playwright MCP. |

