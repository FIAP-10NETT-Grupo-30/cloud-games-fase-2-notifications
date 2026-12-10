# Tech Challenge - FIAP Cloud Games - 10NETT - Group 30 - Phase 2

![Build & Tests](https://github.com/FIAP-10NETT-Grupo-30/cloud-games-fase-2-notifications/actions/workflows/build-and-test.yml/badge.svg)
[![Version](https://img.shields.io/github/v/tag/FIAP-10NETT-Grupo-30/cloud-games-fase-2-notifications?label=version&sort=semver)](https://github.com/FIAP-10NETT-Grupo-30/cloud-games-fase-2-notifications/tags)

## Notifications Microservice (NotificationsWorker)

This repository contains the **Notifications Microservice** of the FIAP Cloud Games application, responsible for sending email notifications to users in response to events from other microservices in the event-driven microservices architecture.

---

## Table of Contents 📝

- Documents
  - [Phase 2 TC Instructions (Orchestration Repository)](https://github.com/FIAP-10NETT-Grupo-30/cloud-games-fase-2-orchestration/blob/main/docs/TC-NETT-FASE-2.md)
  - [Collaboration Process (Orchestration Repository)](https://github.com/FIAP-10NETT-Grupo-30/cloud-games-fase-2-orchestration/blob/main/docs/PROCESSO-COLABORACAO.md)
  - [Flows (Orchestration Repository)](https://github.com/FIAP-10NETT-Grupo-30/cloud-games-fase-2-orchestration/blob/main/docs/Fluxos/README.md)
  - [Kubernetes](./k8s/README.md)
- [About this Microservice](#sobre-este-microsservico)
  - [Responsibilities](#responsabilidades)
  - [Integration Flows](#fluxos-de-integracao)
- [How to run the project](#como-rodar-o-projeto)
  - [Prerequisites](#pre-requisitos)
  - [Running locally with Docker Compose](#executando-localmente-com-docker-compose)
  - [Running locally with .NET](#executando-localmente-com-net)
  - [Kubernetes Deployment](#deploy-no-kubernetes)
- [Folder Structure](#estrutura-de-pastas)
- [Project Architecture](#arquitetura-do-projeto)
- [Environment Variables](#variaveis-de-ambiente)

---

<a id="sobre-este-microsservico"></a>
## About this Microservice 🎯

<a id="responsabilidades"></a>
### Responsibilities

The **Notifications Microservice** is responsible for:

- ✅ **Email Delivery**: Simulated email delivery (console logging) for various system events
- ✅ **User Event Consumption**: Processes signup, email confirmation, first access, and password recovery events
- ✅ **Payment Event Consumption**: Processes payment succeeded, refunded, and payment link generated events
- ✅ **Notification Logging**: Stores the history of all sent notifications
- ✅ **Background Worker**: Runs as a background service consuming messages continuously

<a id="fluxos-de-integracao"></a>
### Integration Flows

#### 1️⃣ Welcome Flow (User Signup)

```mermaid
sequenceDiagram
    participant UsersAPI
    participant RabbitMQ
    participant NotificationsWorker

    UsersAPI->>RabbitMQ: Publish UserSignedUpEvent
    RabbitMQ->>NotificationsWorker:  Consume UserSignedUpEvent
    NotificationsWorker->>NotificationsWorker: Record Notification
    NotificationsWorker->>NotificationsWorker: "Send" Welcome Email
```

**Event Consumed:**
- **Queue**: `notifications.events`
- **Event**: `UserSignedUpEvent`
- **Data**: `Id`, `Name`, `Email`, `ConfirmationToken`
- **Action**:  Sends a welcome email with a confirmation link

#### 2️⃣ Email Confirmation Flow

```mermaid
sequenceDiagram
    participant UsersAPI
    participant RabbitMQ
    participant NotificationsWorker

    UsersAPI->>RabbitMQ: Publish UserEmailConfirmedEvent
    RabbitMQ->>NotificationsWorker: Consume UserEmailConfirmedEvent
    NotificationsWorker->>NotificationsWorker: Record Notification
    NotificationsWorker->>NotificationsWorker:  "Send" Confirmation Email
```

**Event Consumed:**
- **Queue**: `notifications.events`
- **Event**: `UserEmailConfirmedEvent`
- **Data**: `Id`, `Name`, `Email`
- **Action**:  Sends an email confirming that signup is complete

#### 3️⃣ Invitation Flow (Admin Creates User)

```mermaid
sequenceDiagram
    participant UsersAPI
    participant RabbitMQ
    participant NotificationsWorker

    UsersAPI->>RabbitMQ: Publish UserInvitedEvent
    RabbitMQ->>NotificationsWorker: Consume UserInvitedEvent
    NotificationsWorker->>NotificationsWorker: Record Notification
    NotificationsWorker->>NotificationsWorker:  "Send" Invitation Email
```

**Event Consumed:**
- **Queue**: `notifications.events`
- **Event**: `UserInvitedEvent`
- **Data**: `Id`, `Name`, `Email`, `FirstAccessToken`
- **Action**:  Sends an invitation email with a first-access link

#### 4️⃣ First Access Flow

```mermaid
sequenceDiagram
    participant UsersAPI
    participant RabbitMQ
    participant NotificationsWorker

    UsersAPI->>RabbitMQ: Publish UserFirstAccessedEvent
    RabbitMQ->>NotificationsWorker:  Consume UserFirstAccessedEvent
    NotificationsWorker->>NotificationsWorker: Record Notification
    NotificationsWorker->>NotificationsWorker: "Send" First Access Email
```

**Event Consumed:**
- **Queue**: `notifications.events`
- **Event**: `UserFirstAccessedEvent`
- **Data**: `Id`, `Name`, `Email`
- **Action**:  Sends an email confirming that the password has been set

#### 5️⃣ Password Recovery Flow

```mermaid
sequenceDiagram
    participant UsersAPI
    participant RabbitMQ
    participant NotificationsWorker

    UsersAPI->>RabbitMQ: Publish UserForgotPasswordEvent
    RabbitMQ->>NotificationsWorker: Consume UserForgotPasswordEvent
    NotificationsWorker->>NotificationsWorker: Record Notification
    NotificationsWorker->>NotificationsWorker:  "Send" Recovery Email
```

**Event Consumed:**
- **Queue**: `notifications.events`
- **Event**: `UserForgotPasswordEvent`
- **Data**: `Id`, `Name`, `Email`, `ResetToken`
- **Action**: Sends an email with a password reset link

#### 6️⃣ Password Reset Flow

```mermaid
sequenceDiagram
    participant UsersAPI
    participant RabbitMQ
    participant NotificationsWorker

    UsersAPI->>RabbitMQ:  Publish UserPasswordResetedEvent
    RabbitMQ->>NotificationsWorker: Consume UserPasswordResetedEvent
    NotificationsWorker->>NotificationsWorker: Record Notification
    NotificationsWorker->>NotificationsWorker:  "Send" Confirmation Email
```

**Event Consumed:**
- **Queue**:  `notifications.events`
- **Event**: `UserPasswordResetedEvent`
- **Data**: `Id`, `Name`, `Email`
- **Action**:  Sends an email confirming that the password has been reset

#### 7️⃣ Payment Link Generated Flow

```mermaid
sequenceDiagram
    participant PaymentsAPI
    participant RabbitMQ
    participant NotificationsWorker

    PaymentsAPI->>RabbitMQ:  Publish PaymentLinkGeneratedEvent
    RabbitMQ->>NotificationsWorker: Consume PaymentLinkGeneratedEvent
    NotificationsWorker->>NotificationsWorker: Record Notification
    NotificationsWorker->>NotificationsWorker: "Send" Email with Payment Link
```

**Event Consumed:**
- **Queue**: `notifications.events`
- **Event**: `PaymentLinkGeneratedEvent`
- **Data**: `OrderId`, `UserEmail`, `PaymentTransactionId`, `PaymentLinkUrl`
- **Action**: Sends an email with a payment link

#### 8️⃣ Payment Succeeded Flow

```mermaid
sequenceDiagram
    participant PaymentsAPI
    participant RabbitMQ
    participant NotificationsWorker

    PaymentsAPI->>RabbitMQ: Publish PaymentSucceededEvent
    RabbitMQ->>NotificationsWorker: Consume PaymentSucceededEvent
    NotificationsWorker->>NotificationsWorker:  Record Notification
    NotificationsWorker->>NotificationsWorker: "Send" Purchase Confirmation Email
```

**Event Consumed:**
- **Queue**:  `notifications.events`
- **Event**: `PaymentSucceededEvent`
- **Data**: `OrderId`, `UserEmail`, `PaymentTransactionId`, `ProcessedAt`
- **Action**: Sends an email confirming the approved purchase

#### 9️⃣ Payment Refunded Flow

```mermaid
sequenceDiagram
    participant PaymentsAPI
    participant RabbitMQ
    participant NotificationsWorker

    PaymentsAPI->>RabbitMQ: Publish PaymentRefundedEvent
    RabbitMQ->>NotificationsWorker: Consume PaymentRefundedEvent
    NotificationsWorker->>NotificationsWorker: Record Notification
    NotificationsWorker->>NotificationsWorker: "Send" Refund Confirmation Email
```

**Event Consumed:**
- **Queue**:  `notifications.events`
- **Event**: `PaymentRefundedEvent`
- **Data**: `OrderId`, `UserEmail`, `RefundedAt`
- **Action**: Sends an email confirming that the refund has been processed

---

### Summary of Consumed Events

#### User Events

| Event | Action in Notifications | Consumer |
|--------|----------------------|----------|
| `UserSignedUpEvent` | Sends a welcome email | `UserSignedUpConsumer` |
| `UserEmailConfirmedEvent` | Sends a confirmation email | `UserEmailConfirmedConsumer` |
| `UserInvitedEvent` | Sends an invitation email | `UserInvitedConsumer` |
| `UserFirstAccessedEvent` | Sends a first-access email | `UserFirstAccessedConsumer` |
| `UserForgotPasswordEvent` | Sends a password recovery email | `UserForgotPasswordConsumer` |
| `UserPasswordResetedEvent` | Sends a password reset email | `UserPasswordResetedConsumer` |

#### Payment Events

| Event | Action in Notifications | Consumer |
|--------|----------------------|----------|
| `PaymentLinkGeneratedEvent` | Sends an email with a payment link | `PaymentLinkGeneratedConsumer` |
| `PaymentSucceededEvent` | Sends a purchase confirmation email | `PaymentSucceededConsumer` |
| `PaymentRefundedEvent` | Sends a refund confirmation email | `PaymentRefundedConsumer` |

---

<a id="como-rodar-o-projeto"></a>
## How to run the project ▶️

<a id="pre-requisitos"></a>
### Prerequisites ⚙️

- [Git](https://git-scm.com/downloads) installed on your machine
- [Docker Desktop](https://www.docker.com/get-started) installed and running
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) or later (for local execution without Docker)

<a id="executando-localmente-com-docker-compose"></a>
### Running locally with Docker Compose ⚡

**The recommended way to run the full application is through the [Orchestration Repository](https://github.com/FIAP-10NETT-Grupo-30/cloud-games-fase-2-orchestration)**, which contains all required docker-compose files and scripts.  

See the [Docker Compose execution guide](https://github.com/FIAP-10NETT-Grupo-30/cloud-games-fase-2-orchestration/blob/main/docs/Compose/README.md) in the orchestration repository.  

<a id="executando-localmente-com-net"></a>
### Running locally with .NET 🔧

For local development without Docker:  

1. Clone the repository:  
   ```bash
   git clone https://github.com/FIAP-10NETT-Grupo-30/cloud-games-fase-2-notifications.git
   cd cloud-games-fase-2-notifications
   ```

2. Restore the .NET tools:
   ```bash
   dotnet tool restore
   ```

3. Configure User Secrets:  
   ```bash
   cd src/Fiap.CloudGames.Worker
   dotnet user-secrets init
   
   # Configure the required secrets
   dotnet user-secrets set "RabbitMq: HostName" "localhost"
   dotnet user-secrets set "RabbitMq:UserName" "guest"
   dotnet user-secrets set "RabbitMq: Password" "guest"
   ```

4. Ensure the infrastructure is running: 
   ```bash
   cd ../../cloud-games-fase-2-orchestration
   docker-compose -f docker-compose.infra.yaml up -d
   ```

5. Run the application:
   ```bash
   cd ../cloud-games-fase-2-notifications
   dotnet run --project src/Fiap.CloudGames.Worker
   ```

6. Check the logs:
   - Monitor console logs to check message consumption
   - Open RabbitMQ Management at `http://localhost:15672` to view the queues
   - Simulated emails will appear in the console logs

<a id="deploy-no-kubernetes"></a>
### Kubernetes Deployment ☸️

See the [Kubernetes documentation](./k8s/README.md) for detailed instructions.  

Command summary:  

```bash
# Build the Docker image
docker build -t cloud-games-notifications-svc: latest .

# Apply the manifests
kubectl apply -f k8s/fcg-apps-namespace.yaml
kubectl apply -f k8s/externalnames-service.yaml
kubectl apply -f k8s/notifications-secret.yaml
kubectl apply -f k8s/notifications-configmap.yaml
kubectl apply -f k8s/notifications-service.yaml
kubectl apply -f k8s/notifications-deployment.yaml

# Check the status
kubectl get pods -n fcg-apps

# Check logs (simulated emails)
kubectl logs deployment/notifications-deployment -n fcg-apps -f
```

#### Accessing in Kubernetes

After deployment, the microservice is accessible through **NodePort** on port **30083**:

- **Health Check - Liveness**: `http://localhost:30083/health/live`
- **Health Check - Readiness**: `http://localhost:30083/health/ready`

---

<a id="estrutura-de-pastas"></a>
## Folder Structure 📁

```
├── .config/
│   └── dotnet-tools.json              # .NET CLI tool settings (EF Core)
│
├── k8s/                                # Kubernetes manifests
│   ├── templates/                      # Sample templates for secrets
│   ├── fcg-apps-namespace.yaml         # Kubernetes namespace
│   ├── externalnames-service.yaml      # ExternalNames for RabbitMQ and Loki
│   ├── notifications-secret.yaml       # Secrets (not committed - use the template)
│   ├── notifications-configmap.yaml    # ConfigMaps with non-sensitive settings
│   ├── notifications-service.yaml      # Kubernetes Service (NodePort)
│   ├── notifications-deployment.yaml   # Kubernetes Deployment
│   └── README.md                       # Detailed Kubernetes documentation
│
├── src/
│   ├── Fiap.CloudGames.Worker/        # Worker layer (Background Service)
│   │   ├── Program.cs                  # Application entry point
│   │   └── appsettings.json            # Application settings
│   │
│   ├── Fiap.CloudGames.Application/   # Application services and use cases
│   │   ├── Users/                      # Users context
│   │   │   ├── Consumers/              # User event consumers
│   │   │   └── Events/                 # Event definitions
│   │   └── Payments/                   # Payments context
│   │       ├── Consumers/              # Payment event consumers
│   │       └── Events/                 # Event definitions
│   │
│   ├── Fiap.CloudGames.Domain/        # Entities, Value Objects, Enums, and Interfaces
│   │   └── Notifications/
│   │       ├── Entities/               # Notification
│   │       ├── Enums/                  # NotificationType
│   │       ├── Repositories/           # INotificationRepository
│   │       └── Contracts/              # IEmailService
│   │
│   └── Fiap.CloudGames.Infrastructure/ # Persistence implementations and integrations
│       ├── Notifications/
│       │   ├── Repositories/           # NotificationRepository (optional)
│       │   └── Services/               # EmailService (simulation)
│       └── DependencyInjection.cs      # Dependency configuration
│
├── tests/
│   └── Fiap.CloudGames.Tests/         # Unit Tests
│
├── .dockerignore
├── .editorconfig
├── .gitattributes
├── .gitignore
├── Dockerfile
├── cloud-games-fase-2-notifications.sln
├── global.json
└── README.md
```

---

<a id="arquitetura-do-projeto"></a>
## Project Architecture 🏛️

This microservice follows a **layered architecture** (Clean Architecture / Onion Architecture), separating responsibilities and making maintenance and testing easier.

### Main Layers

- **Worker (Fiap.CloudGames.Worker)**: Background service that runs continuously consuming messages
- **Application (Fiap.CloudGames.Application)**: Event consumers and processing logic
- **Domain (Fiap.CloudGames.Domain)**: Entities, value objects, enums, and interfaces (contracts)
- **Infrastructure (Fiap.CloudGames.Infrastructure)**: Concrete messaging implementations (RabbitMQ/MassTransit) and email service

### Technologies Used

- **Framework**:  .NET 8
- **Application Type**: Background Worker Service
- **Messaging**: RabbitMQ with MassTransit
- **Logging**: Serilog with a Grafana Loki sink
- **Containerization**: Docker (multi-stage build)
- **Orchestration**: Kubernetes

### Dependency Diagram

```mermaid
graph TD
    A[Fiap.CloudGames.Worker] --> B[Fiap.CloudGames.Application]
    A --> D[Fiap.CloudGames.Infrastructure]
    
    B --> C[Fiap.CloudGames.Domain]
    
    D --> C
    D --> F[RabbitMQ]
    D --> G[Loki]
    
    F --> H[Users Events Queue]
    F --> I[Payments Events Queue]
    H --> B
    I --> B
```

### Main Libraries

- `MassTransit.RabbitMQ` - Messaging with RabbitMQ
- `Serilog.AspNetCore` - Structured logging
- `Serilog.Sinks.Grafana.Loki` - Serilog sink for Loki
- `Microsoft.Extensions.Hosting` - Worker Services support

---

<a id="variaveis-de-ambiente"></a>
## Environment Variables 🔐

### Sensitive Settings (Secrets)

These variables must be configured through **User Secrets** (local development) or **Kubernetes Secrets** (production/cluster):

| Variable | Description | Example |
|----------|-----------|---------|
| `RabbitMq__HostName` | RabbitMQ hostname | `rabbitmq-service` |
| `RabbitMq__UserName` | RabbitMQ username | `guest` |
| `RabbitMq__Password` | RabbitMQ password | `***` |

### Non-Sensitive Settings (ConfigMaps)

These variables can be configured through **appsettings.json** (development) or **Kubernetes ConfigMaps** (cluster):

| Variable | Description | Default Value |
|----------|-----------|--------------|
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | `Development` / `Production` |
| `Queues__Notifications__Commands` | Notification command queue name | `notifications.commands` |
| `Queues__Notifications__Events` | Notification event queue name | `notifications.events` |
| `Loki__Url` | Loki server URL for logging | `http://loki-service:3100` |

> ⚠️ **Important**: Never commit files containing real secrets to version control.  Always use the templates available in `k8s/templates/`.

---

## Related Repositories 🔗

- **[Orchestration](https://github.com/FIAP-10NETT-Grupo-30/cloud-games-fase-2-orchestration)**: Docker Compose and Kubernetes for all infrastructure
- **[Users](https://github.com/FIAP-10NETT-Grupo-30/cloud-games-fase-2-users)**: Authentication and authorization microservice
- **[Catalog](https://github.com/FIAP-10NETT-Grupo-30/cloud-games-fase-2-catalog)**: Game and order management microservice
- **[Payments](https://github.com/FIAP-10NETT-Grupo-30/cloud-games-fase-2-payments)**: Payment processing microservice
