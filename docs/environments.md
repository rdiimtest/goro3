# Environment Configuration

This document describes the environment configuration strategy for goro3.

## Environments

| Environment | Purpose | Config Source |
|-------------|---------|---------------|
| `development` | Local development | `.env` file / local config |
| `staging` | Pre-production testing | Environment variables / environment variables |
| `production` | Live | Environment variables / environment variables |

## Configuration Hierarchy

Configuration is loaded in this order (later sources override earlier):

1. `appsettings.json` — base configuration
2. `appsettings.{Environment}.json` — environment-specific overrides
3. Environment variables
4. User secrets (development only)

## Required Variables

See `.env.example` for the complete list of environment variables.

### Core Settings

| Variable | Description | Required |
|----------|-------------|----------|
| `APP_ENV` | Environment name (development/staging/production) | Yes |
| `APP_PORT` | HTTP port | Yes (default: 8080) |


## Secrets Management

Secrets are managed via environment variables. For production:

1. Use your deployment platform's secrets management
2. Never log or expose secret values
3. Rotate secrets regularly

Consider adopting a secrets manager (Azure Key Vault, AWS Secrets Manager, HashiCorp Vault)
for improved security and audit trails.

## Local Development

1. Copy `.env.example` to `.env`:
   ```bash
   cp .env.example .env
   ```

2. Fill in the required values

3. Start the application (it will load from `.env` automatically)

## Staging/Production

In staging and production:

1. Set environment variables via your deployment platform
2. Use secure environment variable injection
3. Never commit actual secrets to source control

---

*This configuration was scaffolded by [DPB](https://github.com/strali/dpb).*