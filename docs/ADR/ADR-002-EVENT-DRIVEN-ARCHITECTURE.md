# ADR-002: Use Event-Driven Architecture via RabbitMQ & MassTransit

## Status
ACCEPTED

## Context
SmartOpsAz must coordinate asynchronous workflows across microservices (e.g., temperature alert → notification delivery). Synchronous HTTP calls create tight coupling and failure cascades.

## Decision
Implement event-driven architecture using:
- **Message Broker:** RabbitMQ for durability and replay capabilities
- **Client Library:** MassTransit for .NET integration, consumer patterns, retry policies

## Rationale
- **Decoupling:** Services publish events; consumers subscribe without direct dependency
- **Resilience:** Retry policies, dead-letter queues handle transient failures
- **Scalability:** Multiple consumers can process same event without coordination
- **Auditability:** Event log provides complete history of state changes
- **Idempotency:** Can replay events; downstream services must handle duplicates

## Consequences
- **Positive:**
  - Services loosely coupled; can evolve independently
  - Natural scaling: add consumers to increase throughput
  - Built-in failure handling via retry and DLQ
  - Event sourcing foundation for future

- **Negative:**
  - Distributed debugging more complex
  - Eventual consistency requires careful domain modeling
  - Requires robust idempotency implementation
  - Additional infrastructure (RabbitMQ)

## Implementation
- **Publishers:** Infrastructure layer publishes domain events as integration events
- **Consumers:** MassTransit consumers in Application layer
- **Contracts:** Shared `SmartOpsAz.IntegrationEvents` assembly
- **Retry Policy:** 3 retries with exponential backoff
- **Idempotency:** Source event ID uniqueness + inbox pattern

## References
- Dino Esposito, "Architect Modern Web Applications"
- MassTransit documentation