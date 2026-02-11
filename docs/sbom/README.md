# Software Bill of Materials (SBOM)

This project generates an SBOM automatically on every CI build.

- **Format:** CycloneDX (JSON)
- **Tool:** Microsoft SBOM Tool
- **Location:** Available as a build artifact in CI

## Why

An SBOM provides a complete list of all components, libraries, and dependencies
used in this software. This supports:

- **Vulnerability management** — cross-reference with known CVEs
- **License compliance auditing** — verify all dependencies meet license requirements
- **Supply chain transparency** — full visibility into third-party components
- **Regulatory compliance** — EU Cyber Resilience Act, US Executive Order 14028

## Viewing the SBOM

1. Navigate to the CI/CD pipeline for the desired build
2. Download the `sbom` artifact
3. Open `sbom.json` in any SBOM viewer or text editor

## Tools for Analysis

- [Dependency-Track](https://dependencytrack.org/) — vulnerability analysis platform
- [Grype](https://github.com/anchore/grype) — vulnerability scanner for SBOMs
- [SBOM Scorecard](https://github.com/eBay/sbom-scorecard) — SBOM quality checker

---

*SBOM generation configured by [DPB](https://github.com/strali/dpb).*