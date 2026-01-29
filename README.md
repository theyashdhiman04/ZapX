## ZapX – High-Performance Message Queue System

**Author: Yash Dhiman (`theyashdhiman04`)**

ZapX is a focused message queue processing system built with .NET 5 and RabbitMQ, designed for Kubernetes deployments. It implements a queue-based load-leveling pattern to handle asynchronous workloads reliably.

### Overview

ZapX includes the following components:
- **ZapX API** (`zapx-api`): ASP.NET Core Web API for queueing messages and inspecting queue state.
- **ZapX Worker** (`zapx-worker`): Background service that consumes messages from RabbitMQ.
- **ZapX Shared** (`zapx-shared`): Shared configuration and utilities.

### Quick start

**Prerequisites**
- .NET 5 SDK or later
- Docker and Docker Compose
- (Optional) Kubernetes cluster

**Run with Docker Compose**

```bash
docker-compose build
docker-compose up --remove-orphans
```

This starts RabbitMQ, the ZapX API (port 81 → container port 80), and the ZapX worker.

### Usage

Key API endpoints (from `zapx-api`):
- **GET `/Messages`** – Returns the number of messages in the queue.
- **POST `/Messages`** – Enqueues a message (raw string payload).
- **GET `/swagger`** – Interactive API documentation.

Example – queue a message:

```bash
curl -X POST http://localhost:81/Messages \
  -H "Content-Type: application/json" \
  -d "Hello from ZapX!"
```

### Development & deployment

- Build locally: `dotnet build ZapX.sln`
- Local services: see `docker-compose.yml`
- Kubernetes manifests: `zapx-api/k8s-docker-desktop-message-queue.yml`

The default queue name is `zapx_queue` (see `zapx-shared/Configurations.cs`).

### License

This project is licensed under the MIT License – see `LICENSE` for full text.

Additional API usage examples will be documented here.
