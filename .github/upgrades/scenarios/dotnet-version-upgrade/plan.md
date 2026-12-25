# Upgrade Plan: GamabelMVC to .NET 10

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Two modern .NET projects with a shallow dependency relationship can be upgraded together. |
| Package Management | Per-Project (defer CPM to post-migration) | With two projects, central package management adds little value during this upgrade. |
| Unsupported Packages | Resolve Inline | The assessment found one incompatible package, a bounded scope for researching a compatible resolution. |
| Unsupported API Handling | Fix Inline | The web project has 22 binary/source-incompatible API findings and the work should complete without temporary stubs. |
| Test Coverage | Skip | Generated behavior-locking tests are opt-in; existing tests will still be run. |

### Selected Strategy
**All-at-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: 2 projects, both on .NET 9, with a shallow dependency structure.

## Projects

- `gamabelmvc.csproj` — ASP.NET Core web application, currently `net9.0`.
- `gamabelmvc.PrsApi.Tests\gamabelmvc.PrsApi.Tests.csproj` — test project, currently `net9.0`, references the web application.

## Tasks

### 01-upgrade-solution: Upgrade all projects to .NET 10

Upgrade both projects together from `net9.0` to `net10.0`. Verify the installed .NET 10 SDK and any repository SDK constraints before editing. The assessment identifies eight package updates, one incompatible package, and 22 binary/source-incompatible API findings in the web application; use the detailed assessment reports to investigate and resolve package and API compatibility. In particular, verify the EF Core/MySQL provider combination before selecting a replacement or retaining any older provider packages, and review the assessment's behavioral-change notices.

Keep package references per-project during the migration. Do not introduce temporary target frameworks, stubs, unrelated feature changes, or edits to pre-existing worktree changes. Include whole-solution build and existing test-suite validation in this task.

**Done when**: Both projects target `net10.0`; dependencies restore without conflicts; the full solution builds with no errors; applicable existing tests pass; API and package findings are resolved or explicitly documented with evidence; and the final task records central package management as a post-migration recommendation, since the projects are SDK-style and on a single TFM.
