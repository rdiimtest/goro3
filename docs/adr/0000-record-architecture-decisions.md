# 0. Record architecture decisions

**Date:** 2026-02-11

**Status:** Accepted

**Deciders:** DPB Agent (AI-assisted)

## Context and Problem Statement

We need to record the architectural decisions made during project scaffolding and development.
These decisions shape the project structure, technology choices, and development practices.
Without documentation, the rationale behind these choices is lost over time.

## Decision

We will use Architecture Decision Records (ADRs), as described by Michael Nygard in his article
"Documenting Architecture Decisions".

## Rationale

ADRs provide a lightweight, version-controlled way to document significant architectural decisions.
They capture the context, decision, and consequences in a structured format that is easy to write,
read, and maintain alongside the codebase.

## Alternatives Considered

| Alternative | Reason Not Chosen |
|---|---|
| Wiki pages | Not version-controlled with code, can become stale |
| Design documents | Too heavyweight for individual decisions |
| No documentation | Leads to knowledge loss and repeated discussions |

## Consequences

- Architecture decisions are documented close to the code
- New team members can understand why decisions were made
- Decisions can be revisited and superseded with clear history
- Requires discipline to maintain ADRs as decisions evolve

## Related

- **Files:** `docs/adr/`
