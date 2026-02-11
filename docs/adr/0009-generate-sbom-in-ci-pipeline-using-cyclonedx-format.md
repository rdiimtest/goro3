# 9. Generate SBOM in CI pipeline using CycloneDX format

**Date:** 2026-02-11

**Status:** Accepted

**Deciders:** DPB Agent (AI-assisted)

## Context and Problem Statement

Regulatory requirements (EU CRA, US EO 14028) and enterprise procurement increasingly require Software Bills of Materials for supply chain transparency.

## Decision

Configure CI pipeline to generate SBOM in CycloneDX format using Microsoft SBOM Tool on every build.

## Rationale

Generating SBOM in CI ensures every release has an up-to-date component inventory. This supports vulnerability management, license compliance, and regulatory requirements.

## Alternatives Considered

| Alternative | Reason Not Chosen |
|---|---|
| Manual SBOM generation | Rejected: manual process is error-prone and likely to become stale |
| SPDX format | CycloneDX chosen for broader tooling support |
| CycloneDX format | Selected for security-focused features |

## Consequences

- Every CI build produces an SBOM as a build artifact
- Vulnerability scanners can cross-reference components with CVE databases
- License compliance auditing is automated
- Procurement teams can verify supply chain compliance

## Related

- **Files:** `docs/sbom/README.md`

