# Architecture Notes

## Why this structure?

The solution is split into four backend projects.

## PropFlow.Domain

Contains the core business model.

Examples:

- `Property`
- `Lease`
- `MaintenanceRequest`
- `PropertyCreatedDomainEvent`
- `MaintenanceRequestRaisedDomainEvent`

The domain does not know about HTTP, controllers, EF Core, Swagger, or Vue.

## PropFlow.Application

Contains application workflows.

Example:

- Create property
- List dashboard metrics
- Raise maintenance request
- Assign request
- Resolve request

This is where use cases live.

## PropFlow.Infrastructure

Contains technical implementation details.

Examples:

- EF Core `AppDbContext`
- SQLite persistence
- Database seeding
- Outbox table
- Background outbox processor

## PropFlow.Api

Contains HTTP concerns.

Examples:

- Controllers
- JWT authentication
- CORS
- Swagger
- Health endpoint

## Outbox pattern

When the domain raises an event, `AppDbContext.SaveChangesAsync` writes the event to the `OutboxMessages` table in the same database transaction.

A background worker later processes unprocessed outbox messages.

This prevents a common distributed-system problem:

> The database update succeeds, but publishing the event fails.

In a production AWS architecture, the outbox processor could publish events to:

- Amazon EventBridge
- SNS
- SQS
- Kafka/MSK

## Why SQLite?

SQLite is used only to keep the demo simple and runnable locally.

For production, this could be replaced with:

- PostgreSQL on Amazon RDS
- SQL Server on RDS
- Aurora PostgreSQL

## Observability

The sample uses structured logging through `ILogger`.

In production, this can be extended with:

- OpenTelemetry
- AWS CloudWatch
- Application Insights
- Distributed tracing
- Correlation IDs
