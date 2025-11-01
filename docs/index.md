ZapX - High-Performance Message Queue System
===========================================

ZapX is a lightweight, message-queue based processing system built with .NET 5 and RabbitMQ.
It provides a REST API for publishing messages and a background worker that processes them
asynchronously, making it suitable for load-leveling and decoupled backend workloads.

Core components
---------------
- ZapX API (`zapx-api`): HTTP endpoints for sending messages and inspecting queue status.
- ZapX Worker (`zapx-worker`): Background service that consumes messages from RabbitMQ.
- ZapX Shared (`zapx-shared`): Shared configuration and helper types.

Deployment
----------
- Local development via `docker-compose` using `docker-compose.yml`.
- Kubernetes deployment manifests under `zapx-api/k8s-docker-desktop-message-queue.yml`.

Author
------
Yash Dhiman (`theyashdhiman04`)

