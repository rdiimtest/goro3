# 16. Define API contract using OpenAPI 3.1 with Bruno collection for testing

**Date:** 2026-02-11

**Status:** Accepted

**Deciders:** DPB Agent (AI-assisted)

## Context and Problem Statement

API projects benefit from having a documented contract before implementation, enabling parallel frontend/backend development and contract testing.

## Decision

Generate OpenAPI 3.1 specification stub and Bruno collection for API testing.

## Rationale

OpenAPI is the industry standard for REST API documentation. Bruno provides a Git-friendly, file-based alternative to Postman for API testing.

## Alternatives Considered

| Alternative | Reason Not Chosen |
|---|---|
| Auto-generated OpenAPI only | Frameworks like FastAPI and ASP.NET Core can auto-generate; manual stub ensures early documentation |
| Postman collection | Bruno chosen for Git-friendly file-based format |
| No API documentation | Would make integration difficult for API consumers |

## Consequences

- API structure is documented from project start
- Bruno collection enables quick API testing
- Contract can be validated in CI pipeline

## Related

- **Files:** `docs/api/openapi.yaml`, `docs/api/bruno/bruno.json`, `docs/api/bruno/environments/development.bru`, `docs/api/bruno/environments/staging.bru`, `docs/api/bruno/health/get-health.bru`, `docs/api/bruno/health/get-ready.bru`, `docs/api/bruno/items/list-items.bru`, `docs/api/bruno/items/create-item.bru`

