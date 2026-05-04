# AWS Deployment Notes

This project is local-first, but the architecture can be explained as cloud-ready.

## Simple AWS production shape

Frontend:

- Vue app built as static files
- Hosted in S3
- Delivered through CloudFront

Backend:

- .NET API containerized with Docker
- Hosted in ECS Fargate or AWS App Runner

Database:

- Replace SQLite with Amazon RDS PostgreSQL or SQL Server

Events:

- Outbox processor publishes to EventBridge, SNS, or SQS

Secrets:

- JWT signing key and database connection string stored in AWS Secrets Manager

Observability:

- Logs sent to CloudWatch
- OpenTelemetry traces can be exported to AWS X-Ray or another observability platform
