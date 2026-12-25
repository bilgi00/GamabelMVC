# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

Detailed findings live alongside this file in `assessment/`. This page is the index: read it first, then open only the documents you need.

## Table of Contents

- [Executive Summary](#executive-summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Detailed Reports](#detailed-reports)
  - [Projects Relationship Graphassessment/project-graph.mdassessment/project-graph.md
  - [Aggregate NuGet packages detailsassessment/nuget/aggregate-packages.mdassessment/nuget/aggregate-packages.md
  - [Most Frequent API Issues (complete list)assessment/api-issues/most-frequent-api-issues.mdassessment/api-issues/most-frequent-api-issues.md
  - [Project Details](#project-details)

## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 2 | All require upgrade |
| Total NuGet Packages | 125 | 8 need upgrade |
| Total Code Files | 188 |  |
| Total Code Files with Incidents | 7 |  |
| Total Lines of Code | 38996 |  |
| Total Number of Issues | 48 |  |
| Proposed Target Framework | net10.0 |  |
| Estimated LOC to modify | 37+ | at least 0,1% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Test Coverage | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [gamabelmvc.csprojassessment/projects/gamabelmvc.mdassessment/projects/gamabelmvc.md | net9.0 | 🟢 Low | 🧪 Recommended | 8 | 37 | 0 | 37+ | AspNetCore, Sdk Style = True |
| [gamabelmvc.PrsApi.Tests\gamabelmvc.PrsApi.Tests.csprojassessment/projects/gamabelmvc.PrsApi.Tests.mdassessment/projects/gamabelmvc.PrsApi.Tests.md | net9.0 | 🟢 Low | — | 1 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |

🧪 **Test Coverage** — projects risky enough to add behavior-locking tests before upgrading, to catch regressions the upgrade may introduce. Requires the **dotnet-test** plugin.

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 117 | 93,6% |
| ⚠️ Incompatible | 1 | 0,8% |
| 🔄 Upgrade Recommended | 7 | 5,6% |
| ***Total NuGet Packages*** | ***125*** | ***100%*** |

⚠️ **Held package versions** — Held at Microsoft.EntityFrameworkCore 9.x because no release of Pomelo.EntityFrameworkCore.MySql supports 10.x. 9.x has been out of support since 2026-11-10. See the suggested versions in [aggregate NuGet packagesassessment/nuget/aggregate-packages.mdassessment/nuget/aggregate-packages.md.

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 10 | High - Require code changes |
| 🟡 Source Incompatible | 12 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 15 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 36500 |  |
| ***Total APIs Analyzed*** | ***36537*** |  |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| IdentityModel & Claims-based Security | 7 | 18,9% | Windows Identity Foundation (WIF), SAML, and claims-based authentication APIs that have been replaced by modern identity libraries. WIF was the original identity framework for .NET Framework. Migrate to Microsoft.IdentityModel.* packages (modern identity stack). |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Uri | 9 | 24,3% | Behavioral Change |
| M:Microsoft.Extensions.Configuration.ConfigurationBinder.Get''1(Microsoft.Extensions.Configuration.IConfiguration) | 2 | 5,4% | Binary Incompatible |
| T:Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents | 2 | 5,4% | Source Incompatible |
| T:System.Net.Http.HttpContent | 2 | 5,4% | Behavioral Change |
| F:Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme | 1 | 2,7% | Source Incompatible |
| F:System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub | 1 | 2,7% | Binary Incompatible |
| M:Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerChallengeContext.HandleResponse | 1 | 2,7% | Source Incompatible |
| M:Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents.#ctor | 1 | 2,7% | Source Incompatible |
| M:Microsoft.AspNetCore.Builder.ExceptionHandlerExtensions.UseExceptionHandler(Microsoft.AspNetCore.Builder.IApplicationBuilder,System.String) | 1 | 2,7% | Behavioral Change |
| M:Microsoft.AspNetCore.Builder.ForwardedHeadersExtensions.UseForwardedHeaders(Microsoft.AspNetCore.Builder.IApplicationBuilder) | 1 | 2,7% | Behavioral Change |

The table above is the top 10. See [the complete listassessment/api-issues/most-frequent-api-issues.mdassessment/api-issues/most-frequent-api-issues.md for every affected API.

## Detailed Reports

- [Projects Relationship Graphassessment/project-graph.mdassessment/project-graph.md
- [Aggregate NuGet packages detailsassessment/nuget/aggregate-packages.mdassessment/nuget/aggregate-packages.md
- [Most Frequent API Issues (complete list)assessment/api-issues/most-frequent-api-issues.mdassessment/api-issues/most-frequent-api-issues.md

### Project Details

- [gamabelmvc.csprojassessment/projects/gamabelmvc.mdassessment/projects/gamabelmvc.md
- [gamabelmvc.PrsApi.Tests\gamabelmvc.PrsApi.Tests.csprojassessment/projects/gamabelmvc.PrsApi.Tests.mdassessment/projects/gamabelmvc.PrsApi.Tests.md


