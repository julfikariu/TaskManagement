# TaskManagement (TaskFlow) Microservices

An event-driven task management system built with **.NET 10**, **ASP.NET Core**, **Entity Framework Core**, **MassTransit**, **RabbitMQ**, and **smtp4dev** for local email testing.

## Architecture Overview

This solution separates synchronous API operations from asynchronous background notifications using a message broker:

```
[ Client / TaskFlowUI ]
          │
          ▼  (HTTP / JWT)
[ TaskManagement.Api ] ──────► [ SQL Server (TaskFlowDb) ]
          │
          │  (Publish: TaskAssignedEvent via MassTransit)
          ▼
     [ RabbitMQ ] (AMQP: 5672 | UI: 15672)
          │
          │  (Consume)
          ▼
[ Notification.Service ] ─────► [ smtp4dev ] (SMTP: 2525 | UI: 3000)

```

### Projects in this Solution

* **`TaskManagement.Api`** — REST API with JWT authentication, SQL Server persistence via EF Core, and RabbitMQ event publishing.

* **`TaskManagement.Contracts`** — Shared message contracts/events (e.g., `TaskAssignedEvent`).

* **`Notification.Service`** — .NET Worker Service consuming events via MassTransit and sending HTML email notifications.

* **Frontend (`TaskFlowUI`):** Separate Angular repository — [julfikariu/TaskFlowUI](https://github.com/julfikariu/TaskFlowUI)

## Prerequisites

Make sure the following tools are installed on your local machine:

* [**.NET 10 SDK**](https://dotnet.microsoft.com/)

* [**Docker Desktop**](https://www.docker.com/products/docker-desktop/) (for RabbitMQ and smtp4dev)

* **SQL Server** (LocalDB, SQL Server Express, Developer Edition, or a Docker container)

* **EF Core CLI** (to run database migrations):

  ```bash
  dotnet tool install --global dotnet-ef
  ```

## Quick Start

### 1. Start Infrastructure (RabbitMQ & smtp4dev)

From the root directory (where `docker-compose.yml` is located), run:

```bash
docker compose up -d
```

Verify the containers are healthy:

```bash
docker compose ps
```

| Service | Purpose | URL / Port | Credentials | 
| ----- | ----- | ----- | ----- | 
| **RabbitMQ (AMQP)** | Message broker connection (API & Worker) | `localhost:5672` | `guest` / `guest` | 
| **RabbitMQ (Web UI)** | Management dashboard | `http://localhost:15672` | `guest` / `guest` | 
| **smtp4dev (SMTP)** | Local email server | `localhost:2525` | None | 
| **smtp4dev (Web UI)** | View captured HTML emails | `http://localhost:3000` | None | 

### 2. Configuration

Review your `appsettings.json` files (or use **User Secrets** / environment variables so sensitive keys are never committed to production).

#### `TaskManagement.Api/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TaskFlowDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "CHANGE_THIS_TO_A_STRONG_SECRET_KEY",
    "Issuer": "TaskFlow.Api",
    "Audience": "TaskFlow.Client",
    "ExpirationMinutes": 60
  },
  "RabbitMq": {
    "HostName": "localhost",
    "Port": 5672,
    "UserName": "guest",
    "Password": "guest"
  }
}
```

#### `Notification.Service/appsettings.json`

```json
{
  "RabbitMq": {
    "HostName": "localhost",
    "Port": 5672,
    "UserName": "guest",
    "Password": "guest"
  },
  "Smtp": {
    "Host": "localhost",
    "Port": 2525,
    "FromEmail": "noreply@taskflow.local",
    "FromName": "TaskFlow Notifications"
  }
}
```

> **Important Note on RabbitMQ Ports:** Always connect your .NET apps (`TaskManagement.Api` and `Notification.Service`) to AMQP port **`5672`**, not `15672`. Port `15672` is only for the browser Management UI.

### 3. Apply Database Migrations

Ensure SQL Server is running, then apply the EF Core migrations to create `TaskFlowDb`:

```bash
dotnet ef database update --project TaskManagement.Api
```

### 4. Run the Services

Open two separate terminals from the solution root:

**Terminal 1 — Notification Worker:**

```bash
dotnet run --project Notification.Service
```

**Terminal 2 — API:**

```bash
dotnet run --project TaskManagement.Api
```

### 5. Run the Frontend (TaskFlowUI)

The Angular frontend lives in a separate repository: [TaskFlowUI](https://github.com/julfikariu/TaskFlowUI).

1. Clone and install dependencies:
   ```bash
   git clone https://github.com/julfikariu/TaskFlowUI.git
   cd TaskFlowUI
   npm install
   ```

2. Ensure `proxy.conf.json` points to your running `TaskManagement.Api` URL.

3. Start the Angular dev server with proxy configuration:
   ```bash
   npx ng serve --proxy-config proxy.conf.json
   ```

4. Open the app in your browser (default: `http://localhost:4200`).

## Verifying the End-to-End Flow

1. Authenticate via `TaskManagement.Api` to obtain a JWT token.

2. Create or assign a task using the API endpoint.

3. Open **RabbitMQ Management UI** at `http://localhost:15672` to inspect queues and message activity.

4. Open **smtp4dev Web UI** at `http://localhost:3000` to view the rendered HTML task assignment email.

## Stopping Infrastructure

To stop RabbitMQ and smtp4dev:

```bash
docker compose down
```

## License

This project is for learning and development purposes. Update this section with your preferred license (e.g., MIT).
