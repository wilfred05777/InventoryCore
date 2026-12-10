# Development

Use the workflow in [AGENTS.md](../AGENTS.md). Convert requirements into observable outcomes and identify permissions, compatibility needs, and failure cases before editing. Prefer small changes that can be reviewed and reversed independently.

## Implementation

- Write clear code with cohesive responsibilities and explicit dependencies where they improve testability. Keep behavior at the layer that owns it. Apply SOLID, DRY, KISS, and YAGNI in proportion to the problem.
- Handle invalid inputs, empty states, timeouts, and partial failures deliberately. Give users actionable errors. Use structured logs with severity and correlation IDs where useful. Avoid duplicate logging and sensitive payloads.
- Use semantic markup, keyboard access, visible focus, meaningful labels, and accessible feedback. Use flexible layouts and verify representative narrow and wide viewports.
- Measure latency, query cost, or rendering performance before optimizing. Investigate evidence such as repeated queries, unbounded results, large assets, and slow interactions.

## Source control and dependencies

Inspect status and diffs before and after changes. Keep unrelated work intact and commits focused. Review dependency purpose, support status, license, and security posture using official sources. Pin reproducible installs with the ecosystem's lockfile where applicable. Keep dependency updates reviewable and rerun affected checks.

## Delivery readiness

When an application exists, document reproducible install, build, test, and local startup commands. Use the same checks in CI where practical. Build a versioned artifact and document configuration, health checks, migrations, observability, post-deployment smoke checks, and rollback before deployment. Production deployment requires approval.

For handoff, connect each significant decision or fix to its requirement, tradeoff, or root cause. Explain what the tests demonstrate and how to reproduce the result. A useful learning exercise is to add a boundary-case test, predict the result, and explain any discrepancy after running it.
