# ADR-001: Adopt Clean Architecture for Microservices

## Status
ACCEPTED

## Context
SmartOpsAz requires a maintainable, testable architecture that supports independent microservice development and deployment. The team needs clear separation of concerns and minimal coupling between services.

## Decision
Adopt Clean Architecture (4-layer model) for all microservices:
1. **API Layer** — HTTP Controllers, request/response mapping
2. **Application Layer** — Use cases, business orchestration via MediatR
3. **Domain Layer** — Core business logic, entities, value objects
4. **Infrastructure Layer** — Persistence, messaging, external integrations

## Rationale
- **Testability:** Domain logic is framework-independent; easily unit tested
- **Maintainability:** Clear layer responsibilities reduce coupling
- **Scalability:** Each service can evolve independently
- **Industry Standard:** Widely adopted pattern with proven track record
- **Documentation:** Well-documented with abundant examples

## Consequences
- **Positive:**
  - Easy to test business logic in isolation
  - New developers quickly understand structure
  - Refactoring is localized to layers
  - Dependency inversion enforced

- **Negative:**
  - More files/projects per service (overhead for small services)
  - Interface abstractions required (more code)
  - Learning curve for junior developers

## Implementation
- **Domain Layer:** No external dependencies; contains entities, aggregates, value objects, domain events
- **Application Layer:** Contains MediatR handlers, DTOs, validators, repository interfaces
- **Infrastructure Layer:** Implements repositories, EF Core, external clients, messaging
- **API Layer:** Minimal logic; delegates to Application layer via MediatR

## References
- Robert C. Martin, "Clean Architecture"
- Dino Esposito, "Microsoft .NET Architecture Guidance"