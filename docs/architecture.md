# Architecture

## Purpose

This document will describe the reference architecture used by the lab and how its components communicate.

## Reference flow

```text
Client -> API -> Serverless workloads -> Messaging -> Storage / Database
                         |
                 Security and Monitoring
```

## Design principles

- Prefer managed services for repeatable learning experiments.
- Apply least privilege and encrypt data in transit and at rest.
- Keep provider-specific implementations isolated under `infrastructure/`.
- Record cost, operational complexity, and trade-offs for every exercise.

## Exercises

Add one section per lab with its diagram, assumptions, deployment steps, and cleanup instructions.
