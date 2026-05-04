#Points

## Short project explanation

I built a sample cloud-ready property management application called PropFlow. It has a .NET 8 Web API backend and Vue 3 TypeScript frontend. The backend uses clean architecture, domain-driven design style entities, EF Core, SQLite, JWT authentication, CORS, automated tests, and an outbox pattern to demonstrate event-driven design.

## How it matches the role

### Modern .NET / C#

The backend uses .NET 8, async/await, dependency injection, controllers, DTOs, EF Core, JWT authentication, and background services.

### Web APIs and scalable backend services

The API exposes endpoints for login, dashboard metrics, properties, and maintenance workflows. The application service layer keeps business workflows separate from controllers.

### Vue / TypeScript

The frontend is built with Vue 3 and TypeScript. It has dashboard, property, and maintenance pages.

### Domain-driven design

The domain has business entities such as `Property`, `Lease`, and `MaintenanceRequest`. Business rules are kept inside the domain instead of being spread across controllers.

### Event-driven systems

The domain raises events. EF Core saves those events into an outbox table. A background service processes the outbox messages.

### Observability

The backend uses `ILogger`. The outbox processor logs event processing. This can be extended to OpenTelemetry or AWS CloudWatch.

### AWS readiness

The sample can be explained as deployable to:

- Backend: AWS ECS Fargate, App Runner, or Elastic Beanstalk
- Database: Amazon RDS PostgreSQL or SQL Server
- Frontend: S3 + CloudFront
- Events: EventBridge or SNS/SQS
- Logs: CloudWatch
- Secrets: AWS Secrets Manager

## Senior-level design decisions

- Keep controllers thin.
- Put workflows in application services.
- Put business rules in domain entities.
- Use DTOs instead of exposing EF entities directly.
- Use an outbox for reliable event publishing.
- Use CORS deliberately, not `AllowAnyOrigin` for production.
- Use automated tests for important business rules.
- Use async database operations.
- Keep frontend API communication in one service file.

## Agentic / AI-assisted workflow explanation

For this project, I would use AI tools to:

- Generate first-draft boilerplate
- Review PRs for missed edge cases
- Create unit test ideas
- Explain unfamiliar API behaviour
- Improve documentation
- Refactor repetitive code

But I would still manually review architecture, security, error handling, and performance decisions before merging.
