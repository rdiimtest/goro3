# 11. Establish code ownership via CODEOWNERS file

**Date:** 2026-02-11

**Status:** Accepted

**Deciders:** DPB Agent (AI-assisted)

## Context and Problem Statement

Clear code ownership ensures that the right people review changes and are notified of issues.

## Decision

Configure CODEOWNERS file with team (to be configured) as default owners.

## Rationale

Explicit ownership reduces review bottlenecks and ensures domain experts review relevant changes.

## Consequences

- Pull requests automatically request reviews from code owners
- Ownership is visible and documented
- New team members can identify domain experts

## Related

- **Files:** `.github/CODEOWNERS`

