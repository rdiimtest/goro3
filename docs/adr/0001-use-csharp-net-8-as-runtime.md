# 1. Use CSharp .NET 8 as runtime

**Date:** 2026-02-11

**Status:** Accepted

**Deciders:** DPB Agent (AI-assisted)

## Context and Problem Statement

The project requires a backend API. We need to choose a programming language that provides strong typing, good performance, and enterprise-level tooling.

## Decision

Use CSharp with .NET 8 as the programming language and runtime.

## Rationale

C# with .NET 10 provides excellent performance, strong typing with nullable reference types, mature ecosystem, and first-class async/await support. It's well-suited for enterprise applications with extensive IDE support.

## Alternatives Considered

| Alternative | Reason Not Chosen |
|---|---|
| Java | Similar capabilities but .NET has better async patterns and faster startup |
| Go | Faster startup but less mature ecosystem for web APIs |
| Python | Dynamic typing reduces compile-time safety |

## Consequences

- Development uses CSharp language features and idioms
- Team needs CSharp expertise
- Dependencies managed via NuGet

## Related

- **Files:** `src/goro3/Program.cs`, `src/goro3/Controllers/WeatherForecastController.cs`, `src/goro3/WeatherForecast.cs`

