# Observability

This service is configured for production observability with structured logging,
health checks, and distributed tracing.

## Health Checks

| Endpoint | Purpose | Expected Response |
|----------|---------|-------------------|
| `GET /healthz` | Liveness probe | `200 OK` if process is alive |
| `GET /ready` | Readiness probe | `200 OK` if dependencies are reachable |

### Kubernetes Integration

```yaml
livenessProbe:
  httpGet:
    path: /healthz
    port: 8080
  initialDelaySeconds: 5
  periodSeconds: 10

readinessProbe:
  httpGet:
    path: /ready
    port: 8080
  initialDelaySeconds: 5
  periodSeconds: 5
```

## Structured Logging

All logs are emitted as structured JSON. Key fields:

| Field | Description |
|-------|-------------|
| `timestamp` | ISO 8601 timestamp |
| `level` | Log level: debug, info, warn, error |
| `message` | Human-readable description |
| `traceId` | Distributed trace correlation ID |
| `spanId` | Current span ID |
| `service` | Service name: `goro3` |

### Example Log Entry

```json
{
  "timestamp": "2024-01-15T10:30:00.000Z",
  "level": "info",
  "message": "Request completed",
  "traceId": "abc123",
  "spanId": "def456",
  "service": "goro3",
  "path": "/api/orders",
  "statusCode": 200,
  "durationMs": 45
}
```

## Tracing & Metrics

- **Provider:** OpenTelemetry
- **Exporter:** Console (dev), OTLP (prod)

### Configuration

Configure the OTLP endpoint via environment variables:

```bash
# OpenTelemetry Protocol endpoint
OTEL_EXPORTER_OTLP_ENDPOINT=http://otel-collector:4317

# Service identification
OTEL_SERVICE_NAME=goro3
OTEL_RESOURCE_ATTRIBUTES=deployment.environment=production
```

### Instrumented Operations

- HTTP requests (incoming and outgoing)
- Database queries
- External API calls
- Background jobs

## Recommended Alerts

| Alert | Condition | Severity |
|-------|-----------|----------|
| Health check failing | `/healthz` returns non-200 for > 1 min | Critical |
| High error rate | > 5% 5xx responses in 5 min | High |
| High latency | p95 latency > 2s for 5 min | Medium |
| Memory pressure | Memory > 85% for 10 min | Medium |

## Dashboards

Recommended panels for a service dashboard:

1. Request rate (RPM)
2. Error rate (%)
3. Latency distribution (p50, p95, p99)
4. Active connections
5. Health check status
6. Resource usage (CPU, memory)

---

*Observability configured by [DPB](https://github.com/strali/dpb).*