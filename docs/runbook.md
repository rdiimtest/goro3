# Operations Runbook — goro3

> This runbook was auto-generated during project scaffolding.
> Update it as your deployment and operational procedures evolve.

## Service Overview

| Property | Value |
|----------|-------|
| Service Name | goro3 |
| Language/Runtime | .NET 8 |
| Framework | AspNetCoreWebApi |
| Repository |  |
| CI/CD | .github/workflows/ci.yml |
| Health Check | `GET /healthz` |
| Readiness Check | `GET /ready` |
| Default Port | 8080 |

## Deployment

### Prerequisites

- .NET 8 (or Docker)
- Docker 20.10+
- Docker Compose (optional)

### Deployment Steps

1. **Pull or build the Docker image:**
   ```bash
   # Option A: Pull from registry
   docker pull registry.example.com/goro3:latest

   # Option B: Build locally
   docker build -t goro3:latest .
   ```

2. **Prepare environment:**
   ```bash
   # Create .env file from template
   cp .env.example .env
   # Edit .env with production values
   ```

3. **Run the container:**
   ```bash
   docker run -d \
     --name goro3 \
     -p 8080:8080 \
     --env-file .env \
     --restart unless-stopped \
     goro3:latest
   ```

4. **Using Docker Compose (recommended):**
   ```bash
   docker-compose up -d
   ```

5. **Verify health check:**
   ```bash
   curl http://localhost:8080/healthz
   # Expected: {"status": "healthy"}
   ```

### Verification

After deployment, verify the service is healthy:

```bash
# Check health endpoint
curl -f http://localhost:8080/healthz

# Check readiness endpoint
curl -f http://localhost:8080/ready

# Check logs for errors
docker logs goro3 --tail 100 2>&1 | grep -i error
```

## Rollback Procedure

### Docker Rollback

1. **Identify the last known good version:**
   ```bash
   docker images goro3 --format "{.Tag}\t{.CreatedAt}"
   ```

2. **Stop the current container:**
   ```bash
   docker stop goro3
   docker rm goro3
   ```

3. **Run the previous version:**
   ```bash
   docker run -d \
     --name goro3 \
     -p 8080:8080 \
     --env-file .env \
     goro3:<previous-tag>
   ```

4. **Verify health check passes:**
   ```bash
   curl http://localhost:8080/healthz
   ```

5. **Investigate root cause** before re-deploying the failed version.

## Incident Response

### Severity Levels

| Level | Description | Response Time | Example |
|-------|-------------|---------------|---------|
| SEV-1 | Service completely down | Immediate (< 15 min) | Health check failing, no traffic served |
| SEV-2 | Major functionality impaired | < 1 hour | API returning 500s on critical endpoints |
| SEV-3 | Minor issue, workaround exists | < 4 hours | Non-critical endpoint slow |
| SEV-4 | Cosmetic / low impact | Next sprint | Minor UI issue, typo |

### Incident Checklist

- [ ] **Confirm** the issue (check health endpoints, logs, metrics)
- [ ] **Assess** severity level
- [ ] **Notify** stakeholders (Slack, PagerDuty, etc.)
- [ ] **Investigate** (check recent deployments, error logs)
- [ ] **Mitigate** (apply fix or rollback)
- [ ] **Verify** resolution (health checks pass, errors stop)
- [ ] **Communicate** resolution to stakeholders
- [ ] **Document** post-mortem (for SEV-1 and SEV-2)

### Escalation Path

1. On-call engineer
2. Team lead / Tech lead
3. Engineering manager
4. VP Engineering (SEV-1 only)

## Troubleshooting

### Service Won't Start

1. **Check environment variables** are set correctly:
   ```bash
   # Compare with .env.example
   env | grep -E '^(APP_|DB_|OTEL_)'
   ```

2. **Check logs** for startup errors:
   ```bash
   docker logs goro3 --tail 100
   ```

3. **Verify port 8080 is not in use:**
   ```bash
   lsof -i :8080
   ```

4. **Check resource constraints** (memory, CPU)


### High Error Rate

1. **Check application logs** for error patterns:
   ```bash
   docker logs goro3 2>&1 | grep -i error | tail -50
   ```

2. **Check dependency health** (database, external APIs)

3. **Check recent deployments** — consider rollback

4. **Check resource usage:**
   ```bash
   docker stats goro3
   ```

### High Latency

1. **Check resource usage** (CPU, memory)

2. **Check database query performance**

3. **Check external API latencies**

4. **Review recent code changes** for performance regressions

5. **Scale horizontally** if resource-bound

### Memory Leak Suspected

1. **Monitor memory over time:**
   ```bash
   docker stats goro3 --no-stream
   ```

2. **Check for gradual increase** without corresponding load increase

3. **Restart as temporary mitigation**

4. **Collect heap dump** for analysis (if applicable)

## Monitoring

### Health Endpoints

| Endpoint | Purpose | Expected |
|----------|---------|----------|
| `GET /healthz` | Liveness probe | `200 OK` |
| `GET /ready` | Readiness probe | `200 OK` |

### Key Metrics

| Metric | Description | Alert Threshold |
|--------|-------------|-----------------|
| Request rate | Requests per second | N/A (baseline) |
| Error rate | % of 5xx responses | > 5% for 5 min |
| Latency (p95) | 95th percentile response time | > 2s for 5 min |
| Memory usage | Container memory | > 85% for 10 min |
| CPU usage | Container CPU | > 90% for 10 min |

### Recommended Alerts

| Alert | Condition | Severity | Action |
|-------|-----------|----------|--------|
| Health check failing | `/healthz` non-200 for > 1 min | SEV-1 | Page on-call |
| High error rate | > 5% 5xx in 5 min | SEV-2 | Page on-call |
| High latency | p95 > 2s for 5 min | SEV-3 | Notify Slack |
| Memory pressure | > 85% for 10 min | SEV-3 | Notify Slack |
| Deployment failed | CI/CD pipeline failed | SEV-3 | Notify Slack |

### Log Queries

**Find errors in the last hour:**
```
level:error AND service:goro3 AND @timestamp:[now-1h TO now]
```

**Find slow requests:**
```
service:goro3 AND durationMs:>1000 AND @timestamp:[now-1h TO now]
```

**Trace a specific request:**
```
traceId:<trace-id>
```

## Contacts

| Role | Contact |
|------|---------|
| Team | TBD — TBD |
| On-call | *Configure in PagerDuty / Opsgenie* |
| Security | See [SECURITY.md](../SECURITY.md) |

## Runbook Maintenance

- Review this runbook quarterly
- Update after every significant incident
- Add new troubleshooting entries as issues are discovered
- Keep contact information current

---

*This runbook was generated by [DPB](https://github.com/strali/dpb).*