# 12. Adopt Trunk-Based Development branching strategy

**Date:** 2026-02-11

**Status:** Accepted

**Deciders:** DPB Agent (AI-assisted)

## Context and Problem Statement

Teams need a clear, consistent branching strategy to coordinate development and releases.

## Decision

Use Trunk-Based Development with branch protection on `main`.

## Rationale

Trunk-based development reduces merge conflicts, enables continuous integration, and keeps the main branch always deployable. Ideal for teams practicing CI/CD.

## Alternatives Considered

| Alternative | Reason Not Chosen |
|---|---|
| Trunk-based | Selected for simplicity and CI/CD alignment |
| GitHub Flow | Simple but lacks release branch structure |
| GitFlow | More complex but good for scheduled releases |

## Consequences

- All developers follow Trunk-Based Development workflow
- Branch protection enforces code review on `main`
- CI must pass before merging

## Related

- **Files:** `docs/BRANCHING.md`

