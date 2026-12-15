# Cloud Services Lab

A hands-on laboratory for practicing cloud services across AWS, Azure, and Google Cloud Platform.

## Goals

- Learn the fundamentals of storage, messaging, serverless, databases, security, and monitoring.
- Build equivalent exercises across multiple cloud providers.
- Document architecture decisions, trade-offs, and lessons learned.

## Repository structure

- `src/` — Application code and shared components.
- `docs/` — Architecture notes, provider comparisons, and interview preparation.
- `infrastructure/` — Infrastructure-as-code and provider-specific configurations.

## Suggested learning path

1. Start with storage and messaging fundamentals.
2. Add a serverless API and persistence layer.
3. Secure the application using identity, secrets, and least privilege.
4. Add monitoring, logging, and alerting.
5. Repeat the exercises across AWS, Azure, and GCP.

> Never commit real credentials, secrets, or cloud access keys. Use environment variables and provider secret-management services.
