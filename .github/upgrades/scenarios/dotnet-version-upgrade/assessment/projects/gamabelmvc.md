# gamabelmvc.csproj

[← Back to the assessment index../../assessment.md../../assessment.md

## Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 0
- **Dependants**: 1
- **Number of Files**: 223
- **Number of Files with Incidents**: 6
- **Lines of Code**: 38845
- **Estimated LOC to modify**: 37+ (at least 0,1% of the project)

## Related Projects

**Depended on by (1)** — projects that reference this one:

- [C:\Users\TX120\Documents\GamabelMVC\gamabelmvc.PrsApi.Tests\gamabelmvc.PrsApi.Tests.csproj../projects/gamabelmvc.PrsApi.Tests.mdgamabelmvc.PrsApi.Tests.md

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P2["<b>📦&nbsp;gamabelmvc.PrsApi.Tests.csproj</b><br/><small>net9.0</small>"]
        click P2 "../projects/gamabelmvc.PrsApi.Tests.md"
    end
    subgraph current["gamabelmvc.csproj"]
        MAIN["<b>📦&nbsp;gamabelmvc.csproj</b><br/><small>net9.0</small>"]
        click MAIN "../projects/gamabelmvc.md"
    end
    P2 --> MAIN

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 10 | High - Require code changes |
| 🟡 Source Incompatible | 12 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 15 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 36305 |  |
| ***Total APIs Analyzed*** | ***36342*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.AspNetCore.Authentication.JwtBearer | 9.0.0 | 10.0.16 | 🟡 Potential | NuGet paketinin yükseltilmesi önerilir |
| Microsoft.EntityFrameworkCore | 9.0.0 | 9.0.23 | 🟡 Potential | NuGet paketinin yükseltilmesi önerilir. Held at Microsoft.EntityFrameworkCore 9.x because no release of Pomelo.EntityFrameworkCore.MySql supports 10.x. 9.x has been out of support since 2026-11-10. |
| Microsoft.EntityFrameworkCore.Design | 9.0.0 | 9.0.23 | 🟡 Potential | NuGet paketinin yükseltilmesi önerilir. Held at Microsoft.EntityFrameworkCore 9.x because no release of Pomelo.EntityFrameworkCore.MySql supports 10.x. 9.x has been out of support since 2026-11-10. |
| Microsoft.EntityFrameworkCore.Relational | 9.0.0 | 9.0.23 | 🟡 Potential | NuGet paketinin yükseltilmesi önerilir. Held at Microsoft.EntityFrameworkCore 9.x because no release of Pomelo.EntityFrameworkCore.MySql supports 10.x. 9.x has been out of support since 2026-11-10. |
| Pomelo.EntityFrameworkCore.MySql | 9.0.0 | — | 🟡 Potential | Held at Microsoft.EntityFrameworkCore 9.x because no release of Pomelo.EntityFrameworkCore.MySql supports 10.x. 9.x has been out of support since 2026-11-10. |
| System.Formats.Asn1 | 8.0.1 | 10.0.16 | 🟡 Potential | NuGet paketinin yükseltilmesi önerilir |
| System.Security.Cryptography.Pkcs | 8.0.2 | 10.0.16 | 🟡 Potential | NuGet paketinin yükseltilmesi önerilir |
| System.Text.Json | 9.0.0 | 10.0.16 | 🟡 Potential | NuGet paketinin yükseltilmesi önerilir |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages../nuget/aggregate-packages.md../nuget/aggregate-packages.md.

## Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| IdentityModel & Claims-based Security | 7 | 18,9% | Windows Identity Foundation (WIF), SAML, and claims-based authentication APIs that have been replaced by modern identity libraries. WIF was the original identity framework for .NET Framework. Migrate to Microsoft.IdentityModel.* packages (modern identity stack). |

