# 4. Use GitHub Actions for CI/CD

**Date:** 2026-02-11

**Status:** Accepted

**Deciders:** DPB Agent (AI-assisted)

## Context and Problem Statement

We need a CI/CD solution to automate building, testing, and potentially deploying the application.

## Decision

Use GitHub Actions for continuous integration and deployment.

## Rationale

GitHub Actions is tightly integrated with GitHub, provides generous free tier, and has extensive marketplace of reusable actions.

## Alternatives Considered

| Alternative | Reason Not Chosen |
|---|---|
| CircleCI | GitHub Actions has better GitHub integration |
| Jenkins | GitHub Actions requires less maintenance |

## Consequences

- Pipeline defined in .github/workflows/ci.yml
- Build steps: Checkout code, Setup .NET 10, Restore dependencies, Build, Run tests, Build Docker image
- Automated testing on pull requests and merges

## Related

- **Files:** `.github/workflows/ci.yml`

