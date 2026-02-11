# 6. Use GitHub for source control

**Date:** 2026-02-11

**Status:** Accepted

**Deciders:** DPB Agent (AI-assisted)

## Context and Problem Statement

We need a source control platform to host the repository, manage code reviews, and integrate with CI/CD.

## Decision

Use GitHub as the source control platform.

## Rationale

GitHub provides excellent collaboration features, GitHub Actions for CI/CD, and is the most widely used platform for open source and private repositories.

## Alternatives Considered

| Alternative | Reason Not Chosen |
|---|---|
| GitLab | GitHub has larger community and marketplace |
| Azure DevOps | GitHub preferred for cloud-hosted repos |

## Consequences

- Repository hosted on GitHub
- Pull requests for code review
- Branch protection on main

## Related

- **Files:** `.gitignore`

