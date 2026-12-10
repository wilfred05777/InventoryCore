# InventoryCore engineering instructions

Read [DEVELOPMENT](docs/DEVELOPMENT.md), [ARCHITECTURE](docs/ARCHITECTURE.md), [TESTING](docs/TESTING.md), [SECURITY](docs/SECURITY.md), and [ENVIRONMENT](docs/ENVIRONMENT.md) as relevant. Follow more specific repository instructions and respect the host's authorization and sandbox boundaries.

## Delivery workflow

1. Understand the request and inspect the existing code, instructions, and Git status.
2. Identify constraints, assumptions, and observable acceptance criteria. Plan work in proportion to its complexity.
3. Design the simplest architecture that satisfies the requirements and preserves existing behavior.
4. Where practical, write a failing test that demonstrates the missing behavior, implement the smallest correct change, then refactor with the tests green.
5. Run the relevant build, lint, type, and automated test checks. Diagnose failures, correct causes, and rerun affected checks.
6. For runnable applications, launch locally using the documented entry point. For browser flows, use Playwright MCP to verify acceptance criteria and capture useful evidence. Check security, accessibility, responsive behavior, and performance as applicable.
7. Update documentation with usage, decisions, tradeoffs, and limitations. Report checks actually run, their outcomes, and the local preview URL when verified and available. Explain skipped or blocked checks and why.

Proceed autonomously within authorized scope. Pause for required approvals or decisions that materially change scope. For tasks without application changes, verify the actual deliverables and mark application checks inapplicable.

## Engineering standards

- Use clear names, cohesive modules, and explicit boundaries. Apply SOLID, DRY, KISS, and YAGNI pragmatically. Reuse established patterns and extract abstractions when concrete duplication or change pressure warrants them.
- Validate external inputs and handle expected failures at boundaries. Keep business rules testable independently of transport, storage, and UI where practical.
- Prefer official documentation and stable, supported dependencies. Use Playwright for browser testing, Microsoft Learn for Microsoft technologies, and OpenAI Developer Docs for OpenAI integrations.
- Preserve user changes. Review diffs and Git status, keep changes focused, and follow repository conventions. Keep credentials out of commits, logs, reports, and screenshots.
- Preserve sandbox restrictions. Obtain approval before destructive database operations, production deployment, system-wide installations, or spending additional money. Never bypass security controls or operate on unrelated projects.
- Tie verification to acceptance criteria. Never claim a test passed unless it ran successfully. Store sanitized screenshots and test results in the workspace artifact directories.
- Explain material design decisions, root causes, and test strategy. Offer a short hands-on exercise when it helps the user verify or extend the work independently.
