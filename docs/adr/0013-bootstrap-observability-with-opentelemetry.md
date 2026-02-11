# 13. Bootstrap observability with opentelemetry

**Date:** 2026-02-11

**Status:** Accepted

**Deciders:** DPB Agent (AI-assisted)

## Context and Problem Statement

Production services need observability from day one: structured logging, health checks, and distributed tracing.

## Decision

Configure opentelemetry with structured JSON logging, /healthz and /ready endpoints, and distributed tracing.

## Rationale

Having observability built in from the start prevents debugging production issues without visibility. OpenTelemetry provides vendor-neutral instrumentation.

## Alternatives Considered

| Alternative | Reason Not Chosen |
|---|---|
| OpenTelemetry | Selected for vendor-neutral, standards-based observability |
| Application Insights | Azure-specific, less portable |
| Datadog | Proprietary but feature-rich |
| None | Would leave the service unobservable in production |

## Consequences

- All logs are structured JSON with correlation IDs
- Health checks at /healthz (liveness) and /ready (readiness)
- Distributed traces connect requests across services
- Metrics available for dashboards and alerting

## Related

- **Files:** `docs/observability.md`, `Extensions/ObservabilityExtensions.cs`

