# 2. Use ASP.NET Core Web API as web framework

**Date:** 2026-02-11

**Status:** Accepted

**Deciders:** DPB Agent (AI-assisted)

## Context and Problem Statement

We need a web framework for the C# REST API that provides routing, serialization, and middleware support.

## Decision

Use ASP.NET Core Web API as the web framework for the REST API.

## Rationale

ASP.NET Core Web API is the standard choice for .NET APIs. It provides excellent performance, built-in dependency injection, OpenAPI support via Swashbuckle, and mature middleware pipeline.

## Alternatives Considered

| Alternative | Reason Not Chosen |
|---|---|
| Minimal APIs | Controller-based approach provides better organization for larger APIs |
| Carter | ASP.NET Core has better documentation and community support |

## Consequences

- API follows framework conventions and patterns
- Route definitions use framework-specific syntax
- Middleware pipeline follows framework architecture

## Related

- **Files:** `src/goro3/appsettings.json`, `src/goro3/appsettings.Development.json`

