# ADR-003: Apply Domain-Driven Design (DDD) Principles

## Status
ACCEPTED

## Context
SmartOpsAz models complex business domains (asset lifecycle, alert management, device monitoring). Clear modeling reduces bugs and enables business stakeholders to validate logic.

## Decision
Apply DDD principles:
- **Ubiquitous Language:** Domain-specific terminology in code (e.g., "Alert," "Threshold," "Severity")
- **Aggregates:** Root entities with clear boundaries (e.g., Alert, Notification, TemperatureSensor)
- **Value Objects:** Immutable types representing domain concepts (e.g., AlertSeverity)
- **Domain Events:** Domain model publishes events on state changes
- **Bounded Contexts:** Each microservice is a bounded context with its own domain model

## Rationale
- **Communication:** Domain language matches business requirements
- **Correctness:** Business rules enforced at aggregate boundary
- **Evolution:** Aggregates can evolve without affecting other services
- **Testing:** Business logic is testable without frameworks

## Consequences
- **Positive:**
  - Business stakeholders validate domain model correctness
  - Aggregates prevent invalid state combinations
  - Clear service boundaries align with business domains
  - Business rules explicit in code

- **Negative:**
  - Requires more upfront analysis
  - Developers need DDD training
  - Can lead to over-engineering if not careful

## Implementation
- **Aggregates:**
  - Alert: manages alert lifecycle (active → acknowledged → resolved)
  - TemperatureSensor: manages readings and threshold evaluation
  - IoTDevice: manages heartbeat and offline state
  - InventoryItem: manages asset lifecycle

- **Value Objects:**
  - AlertSeverity: Information, Warning, Critical
  - AlertStatus: Active, Acknowledged, Resolved
  - NotificationChannel: Email, Teams, Log

- **Domain Events:**
  - AlertCreatedEvent
  - TemperatureAlertRaisedEvent
  - DeviceOfflineEvent
  - NotificationSentEvent

## References
- Eric Evans, "Domain-Driven Design"
- Vaughn Vernon, "Implementing Domain-Driven Design"