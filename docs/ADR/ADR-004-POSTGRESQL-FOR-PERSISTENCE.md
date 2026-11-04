# ADR-004: Use PostgreSQL for Relational Persistence

## Status
ACCEPTED

## Context
SmartOpsAz requires persistent storage for audit trails, historical data, and complex queries. Team has PostgreSQL expertise; enterprise features needed.

## Decision
Use PostgreSQL as the primary relational database:
- **Deployment:** One database per microservice (database per service pattern)
- **ORM:** Entity Framework Core for .NET integration
- **Versioning:** Database migrations via EF Core
- **Connection Pool:** npgsql connection pooling

## Rationale
- **Data Integrity:** ACID compliance ensures consistency
- **Complex Queries:** SQL supports rich joins and aggregations
- **Audit Trail:** Immutable history tables for compliance
- **Enterprise:** Proven reliability, managed services available (Azure Database for PostgreSQL)
- **Team Expertise:** Team has PostgreSQL experience

## Consequences
- **Positive:**
  - Strong ACID guarantees
  - Excellent JSON support for flexible schemas
  - Proven scalability (millions of rows per table)
  - Rich ecosystem of tools and libraries

- **Negative:**
  - Vertical scaling limits (sharding required for massive scale)
  - Requires careful indexing for performance
  - Schema migrations can be complex in production
  - Per-service database increases operational overhead

## Implementation
- **Database Per Service:** Each microservice owns its database (InventoryService → inventorydb, etc.)
- **Migrations:** EF Core migrations applied via Docker migration containers
- **Unique Constraints:** Enforced at database level for critical properties
- **Soft Deletes:** Global EF query filters (`WHERE IsDeleted = false`)
- **Indexing:** Strategic indexes on commonly filtered columns

## Future Considerations
- Azure Database for PostgreSQL managed service for production
- Read replicas for reporting queries
- Backup and recovery procedures

## References
- PostgreSQL Documentation
- Entity Framework Core Documentation
- AWS RDS Best Practices