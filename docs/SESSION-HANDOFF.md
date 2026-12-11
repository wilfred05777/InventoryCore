# Phase 3 session handoff

The pause point had working scaffolding for Blazor, a SQLite migration and snapshot, page layouts, and an unimplemented inventory service. The baseline Git commit was `f3e420e`. Application files were still untracked.

## Evidence at the pause point

- An early fully compiled run recorded 11 inventory fixture failures from `PendingModelChangesWarning`, plus one passing template test. The template test was subsequently removed.
- The next compile attempt reported missing Razor references during scaffolding. Adding the imports and gateway resolved those errors.
- The migration snapshot was made explicit. The filtered `CreationPersistsAcrossConnections` run then applied the migration and reached the service stub, where it failed with `NotImplementedException`.
- Historical results remain in `artifacts/test-results/red.trx` and `artifacts/test-results/red-creation.trx`.

## After resuming

The service now implements the inventory acceptance criteria. The Release build and all 11 xUnit cases passed. A separate synthetic database backed the Playwright workflow checks. See [Testing](TESTING.md) for evidence and [README](../README.md) for startup. If development resumes again, start from the working prototype and use the tests before changing the schema or transaction logic.

## Release checkpoint

The [v0.1.0 verification report](UAT-REPORT.md) records the December 11 closure results and proposed release commit and tag. The preview database was checked read-only. Browser mutations and the process restart check used a separate SQLite file. The release commit and tag require approval.

## Maintenance map

| Source | Responsibility |
| --- | --- |
| [Program.cs](../src/InventoryCore/Program.cs) | Application entry point. Configures Kestrel, dependency injection, static web assets, antiforgery, migration and optional seeding. |
| [App.razor](../src/InventoryCore/Components/App.razor) and [Routes.razor](../src/InventoryCore/Components/Routes.razor) | Load the styles and Blazor runtime, enable interactive server rendering and map routes to Razor pages. |
| [ProductEditor.razor](../src/InventoryCore/Components/Pages/ProductEditor.razor) and [Stock.razor](../src/InventoryCore/Components/Pages/Stock.razor) | Bind form input, display validation or success feedback and call the injected inventory gateway. |
| [InventoryGateway.cs](../src/InventoryCore/Data/InventoryGateway.cs) | Uses the injected DbContext factory to open one EF context per operation. Converts unexpected database failures to a safe UI message. |
| [InventoryService.cs](../src/InventoryCore/Data/InventoryService.cs) | Normalizes SKUs, validates writes, and performs create, update, archive and stock movement operations. The database predicate guards the stock update, and one transaction commits the balance and movement. |
| [InventoryDb.cs](../src/InventoryCore/Data/InventoryDb.cs) and [InitialInventory.cs](../src/InventoryCore/Data/InitialInventory.cs) | Define the EF model and versioned SQLite schema. A product can have many movements. Each movement has a required product foreign key and snapshots SKU, name and resulting balance. Prices are stored in cents. |
| [InventoryTests.cs](../tests/InventoryCore.Tests/InventoryTests.cs) | Tests business behavior through real SQLite connections. The rollback case forces the ledger insert to fail. The concurrency case runs simultaneous withdrawals on separate connections. Playwright covers the UI and browser-to-server path. |

## Independent practice

- Add an xUnit case that tries to post stock to an archived product. Predict the exception, then assert both the balance and ledger stay unchanged.
- In a disposable local database, create a product at $12.50 with threshold 3. Receive 5 units and withdraw 2. Explain why the item appears in the low-stock report and reconcile its $37.50 value with the ledger and dashboard.
- Trace a stock-out from the Razor submit handler into `MoveAsync`. Identify where invalid input is rejected and which assertion would catch a balance update that committed without its movement.
