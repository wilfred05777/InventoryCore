# Environment

Open `C:\AI-Development\InventoryCore` in VS Code. Use a PowerShell terminal rooted there and start Codex from an authorized installation. Keep machine-specific MCP and authentication configuration outside version control. See the [official Codex configuration documentation](https://learn.chatgpt.com/docs/configuration).

## Phase 2 verification

| Component | Evidence |
| --- | --- |
| VS Code | `code --version` reported 1.148.0. The command also emitted a Windows Crashpad access warning. |
| Codex CLI | The executable bundled with the VS Code extension reported `0.176.0-alpha.10`. The shell could not resolve `codex` on PATH. Running the bundled CLI's MCP inventory failed because it could not resolve its home directory in the managed shell. |
| Playwright MCP | PASS in the connected session. Opened `https://example.com/` in an isolated context, read the title `Example Domain`, confirmed the page had no main heading, captured a screenshot in memory, and closed the browser. |
| Microsoft Learn MCP | PASS in the connected session. Searched for ASP.NET Core Web API and fetched [Create web APIs with ASP.NET Core](https://learn.microsoft.com/aspnet/core/web-api/?view=aspnetcore-11.0). |
| OpenAI Developer Docs MCP | PASS in the connected session. Searched for the Responses API and fetched [Migrate to the Responses API](https://developers.openai.com/api/docs/guides/migrate-to-responses). Phase 2 also verified retrieval of the [project instructions guide](https://learn.chatgpt.com/docs/agent-configuration/agents-md#layer-project-instructions). |

From a terminal where `codex` resolves and can read the existing user configuration, run `codex mcp list` to check registrations and start `codex` from the repository root. Confirm it loaded `AGENTS.md`, then run a read-only tool probe if CLI-specific connectivity needs verification. The connected-session results above establish MCP connectivity for this session. Standalone CLI registrations and tool access remain unverified.

Use Playwright for UI inspection and functional checks, Microsoft Learn for C#, .NET, and ASP.NET Core guidance, and OpenAI Developer Docs for AI applications, APIs, agents, and integrations. If a server is unavailable, record the verification gap. Label any authorized fallback separately.

## Local evidence

Direct Playwright screenshots to `artifacts/screenshots/` and test output to `artifacts/test-results/`. Use unique, descriptive filenames and tool-supported paths that resolve inside the workspace. Playwright MCP may also produce navigation snapshots under `.playwright-mcp/`. Each evidence directory has a `.gitkeep` eligible for version control so a checkout can recreate it once committed. Generated evidence is ignored by Git.

Phase 2 has no application server, application test suite, or preview URL.
