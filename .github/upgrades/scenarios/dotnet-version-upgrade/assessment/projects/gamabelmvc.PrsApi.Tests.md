# gamabelmvc.PrsApi.Tests\gamabelmvc.PrsApi.Tests.csproj

[← Back to the assessment index../../assessment.md../../assessment.md

## Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 5
- **Number of Files with Incidents**: 1
- **Lines of Code**: 151
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

## Related Projects

**Depends on (1)** — projects this one references:

- [C:\Users\TX120\Documents\GamabelMVC\gamabelmvc.csproj../projects/gamabelmvc.mdgamabelmvc.md

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["gamabelmvc.PrsApi.Tests.csproj"]
        MAIN["<b>📦&nbsp;gamabelmvc.PrsApi.Tests.csproj</b><br/><small>net9.0</small>"]
        click MAIN "../projects/gamabelmvc.PrsApi.Tests.md"
    end
    subgraph downstream["Dependencies (1)"]
        P1["<b>📦&nbsp;gamabelmvc.csproj</b><br/><small>net9.0</small>"]
        click P1 "../projects/gamabelmvc.md"
    end
    MAIN --> P1

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 195 |  |
| ***Total APIs Analyzed*** | ***195*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| xunit | 2.9.2 | — | 🔵 Optional | NuGet paketi kullanım dışı |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages../nuget/aggregate-packages.md../nuget/aggregate-packages.md.

