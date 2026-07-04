# Architecture decisions

## Modular monolith first

Business capabilities are isolated at the API boundary while sharing one transactional database. Kafka topics form durable integration contracts, allowing transport, passes, and compliance to become independently deployable services when load or team ownership justifies the operational cost.

## Security

- JWTs contain only identity and role claims and expire after eight hours.
- Controllers enforce role policies; the UI hides inaccessible modules but is not a security boundary.
- Pass lookups are cached in Redis and revocation evicts immediately.
- Biometric data stays with an accredited provider. AeroOps stores only a short-lived verification reference.
- Every mutation writes an actor-attributed audit record.

## Scale and resilience

- API instances are stateless and sit behind YARP (or a cloud-managed gateway/load balancer).
- Operational rows carry airport and region keys for pruning, partitioning, and residency.
- Kafka decouples crew transport updates; consumers must be idempotent by event/entity ID.
- Redis is an optimization: pass validation falls back to SQL Server.
- Prometheus scrapes HTTP metrics; Grafana is provisioned with the Prometheus source.

## Event catalog

| Topic | Producer | Purpose |
|---|---|---|
| `crew.transport.assigned` | Transport | Dispatch, mobile notifications, SLA clocks |
| `pass.issued` | Passes | Security system synchronization (planned) |
| `flight.changed` | Flights | Gate and crew downstream updates (planned) |
| `compliance.breach` | Compliance | Regulator alert fan-out (planned) |

## Next production increments

Adopt transactional outbox publishing, refresh tokens and key rotation, granular airport/zone permissions, EF migrations, OpenTelemetry traces, Kafka schema registry, dead-letter topics, rate limiting, idempotency keys, and integration/contract tests against containerized dependencies.
