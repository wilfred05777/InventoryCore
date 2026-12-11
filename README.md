# InventoryCore

InventoryCore is a single-user local inventory prototype built with .NET 10, Blazor, EF Core, and SQLite. It includes a dashboard, searchable catalog, stock ledger, and inventory reports.

## Run locally

From the repository root in PowerShell with the .NET 10 SDK installed:

```powershell
$env:DOTNET_CLI_HOME = "$PWD/.local/dotnet"
$env:NUGET_PACKAGES = "$PWD/.local/packages"
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
dotnet restore --locked-mode
$env:Inventory__DatabasePath = "$PWD/.local/inventory-preview.db"
dotnet run --project src/InventoryCore -c Release --no-launch-profile
```

Open [InventoryCore](http://127.0.0.1:5189/). To stop the application, press Ctrl+C in the terminal running it. To restart from the repository root in the same terminal, run:

```powershell
$env:Inventory__DatabasePath = "$PWD/.local/inventory-preview.db"
dotnet run --project src/InventoryCore -c Release --no-build --no-launch-profile
```

Run the full start block from a new terminal or after source edits. Reload browser tabs after restart if the environment uses ephemeral data-protection keys. Keep the same database path to retain your records. The application applies its migration on startup and seeds a new catalog with synthetic data. Set `$env:Inventory__SeedDemo = 'false'` and use a separate, fresh database path for an empty catalog. With no override, the application uses `inventory.db` under its content root.

Run `dotnet test --no-restore -c Release` after restore. Use the [acceptance criteria](docs/REQUIREMENTS.md) to check workflows manually. Shared deployment requires authentication and role-based authorization.

Open this folder in VS Code. Start Codex from the workspace root and review [AGENTS.md](AGENTS.md) for persistent repository guidance. See [Environment](docs/ENVIRONMENT.md) for the current tooling status and MCP verification.

| Guide | Scope |
| --- | --- |
| [Development](docs/DEVELOPMENT.md) | Workflow, code quality, Git, and delivery |
| [Architecture](docs/ARCHITECTURE.md) | Boundaries, APIs, data, and design decisions |
| [Testing](docs/TESTING.md) | Test strategy and verification evidence |
| [Security](docs/SECURITY.md) | Authorization, secrets, and secure coding |
| [Environment](docs/ENVIRONMENT.md) | VS Code, Codex CLI, MCP, and artifact paths |
| [Changelog](docs/CHANGELOG.md) | Repository changes |
| [v0.1.0 verification](docs/UAT-REPORT.md) | Owner acceptance, independent tests, and the release proposal |

See the [session handoff](docs/SESSION-HANDOFF.md) for the migration and test history.
