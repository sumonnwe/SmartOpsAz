# ADR-005: Use Redis for Caching and Session Storage

## Status
ACCEPTED

## Context
DashboardService requires fast access to aggregated metrics (device counts, alert summaries). Repeated database queries impact latency. Real-time updates needed via pub/sub.

## Decision
Use Redis for:
- **Read-Model Projections:** Dashboard metrics cached in Redis
- **Cache Invalidation:** Event consumers update cache on state changes
- **Pub/Sub:** Real-time updates to connected clients (future SignalR)

## Rationale
- **Performance:** In-memory access (microseconds vs milliseconds for disk)
- **Scalability:** High throughput, low latency
- **Simplicity:** Strings, hashes, sets, sorted sets cover common patterns
- **Pub/Sub:** Native support for real-time messaging
- **Cloud Ready:** Redis available on major cloud platforms

## Consequences
- **Positive:**
  - Dashboard queries sub-millisecond
  - Reduced load on primary PostgreSQL
  - Natural cache invalidation via events

- **Negative:**
  - Additional infrastructure to manage
  - Data loss if Redis container restarts (ephemeral by design)
  - Requires cache warming on startup

## Implementation
- **DashboardService:** Consumes events, updates Redis keys
- **Projections:** Structured keys (e.g., `dashboard:summary:assets:count`)
- **TTL:** Keys set to reasonable TTL (e.g., 24 hours)
- **Initialization:** Query database on Redis cache miss

## References
- Redis Documentation
- Martin Fowler, "CQRS and Event Sourcing"