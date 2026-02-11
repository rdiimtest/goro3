# 15. Structure environment configuration with appsettings hierarchy using environment variables

**Date:** 2026-02-11

**Status:** Accepted

**Deciders:** DPB Agent (AI-assisted)

## Context and Problem Statement

Applications need clear separation between environment-specific settings and consistent configuration loading.

## Decision

Use appsettings hierarchy configuration hierarchy using environment variables for managing environment-specific settings.

## Rationale

Structured configuration prevents hardcoded values, simplifies deployments across environments, and provides a clear pattern for secrets management.

## Alternatives Considered

| Alternative | Reason Not Chosen |
|---|---|
| Environment variables only | Simple but lacks structure for complex configuration |
| Single config file | Doesn't support environment-specific overrides |
| Secrets manager | Not selected — using environment variables for simplicity |

## Consequences

- Configuration is separated by environment
- Sensitive values are not committed to source control
- .env.example documents required variables

## Related

- **Files:** `docs/environments.md`, `src/goro3/appsettings.Staging.json`, `src/goro3/appsettings.Production.json`

