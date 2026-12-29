# CloudFlow — Azure Capability Learning Plan
## .NET Order Processing Platform

**Purpose:** Practice Azure cloud and integration capabilities by building a realistic .NET application without Dynamics 365 or Dataverse.

**Current environment**
- Visual Studio 2022
- .NET 8
- Microsoft SQL Server / local SQL environment
- Azure free-trial account
- Azure CLI (install or verify)
- Git and GitHub (recommended)

> **Runtime note (December 2026):** .NET 8 reached the end of Microsoft support on November 10, 2026. You can use your installed .NET 8 environment to learn and complete the local app, but install .NET 10 LTS alongside it for a supported portfolio/deployment target. For new Azure Functions, prefer the .NET isolated worker model. Check the current Azure hosting/runtime matrix before deployment.

---

## 1. Project

**Project name:** CloudFlow  
**Repository:** `CloudFlow`  
**Solution:** `CloudFlow.sln`

### Business scenario
Build a small order-processing backend for a fictional online store. Customers place orders; the system saves them, queues work, simulates payment and inventory checks, updates order status, and sends a notification.

No real payment provider is needed. Use a mock payment service that can deliberately return success, failure, or timeout.

### Core user stories
- As a customer, I can browse products and submit an order.
- I receive an order ID immediately after submission.
- I can check the order's current status.
- Background processing can continue if an external service is temporarily unavailable.
- Failed messages can be inspected and safely retried.
- Developers can trace a request across the API, queue, Function, and notification workflow.

## 2. Target architecture

```text
Client / Swagger
      |
      v
ASP.NET Core Web API (.NET)
      |
      +----> Local SQL Server initially
      |       Products, Orders, OrderItems, IntegrationLogs
      |
      +----> Order message (outbox / reliable publishing)
                    |
                    v
             Azure Service Bus Queue
                    |
                    v
             Azure Function (.NET isolated)
                    |
          +---------+---------+
          |                   |
          v                   v
    Mock Payment API    Inventory service
          |                   |
          +---------+---------+
                    |
                    v
             Update order status
                    |
                    v
             Logic App notification

Key Vault ---> Secrets for cloud components
Application Insights ---> Logs, metrics, distributed tracing
Azure Storage ---> Optional receipt / report storage
Azure App Service ---> Host API
Azure DevOps or GitHub Actions ---> CI/CD
Bicep ---> Infrastructure as Code
```

Build incrementally. Do not create every Azure resource on the first day.

## 3. Solution structure

```text
CloudFlow/
├── CloudFlow.sln
├── src/
│   ├── CloudFlow.Api/
│   ├── CloudFlow.Domain/
│   ├── CloudFlow.Application/
│   ├── CloudFlow.Infrastructure/
│   ├── CloudFlow.OrderProcessor.Functions/
│   └── CloudFlow.Contracts/
├── tests/
│   ├── CloudFlow.UnitTests/
│   └── CloudFlow.IntegrationTests/
├── infra/
│   └── main.bicep
├── docs/
│   ├── architecture.md
│   └── decisions.md
└── README.md
```

Use a simple layered architecture. Add abstractions only where they help testing, separation, or swapping infrastructure.

## 4. Capability roadmap

### Phase 0 — Environment and Azure cost safety
**Time:** Half day

- [ ] Verify Visual Studio 2022 workloads for ASP.NET and Azure development.
- [ ] Verify `dotnet --list-sdks` and `az --version`.
- [ ] Install .NET 10 SDK side-by-side with .NET 8 for supported future deployments.
- [ ] Verify SQL Server connection and create a local development database.
- [ ] Create a GitHub repository and initial solution.
- [ ] Review Azure free-trial balance, service eligibility, and regional availability.
- [ ] Set an Azure budget alert (it warns you; it does not stop resources automatically).
- [ ] Tag resources with `Project=CloudFlow`, `Environment=Dev`, and `Owner=Personal`.
- [ ] Keep a resource inventory and cleanup checklist.

**Deliverable:** Ready local environment and cost-conscious Azure subscription.

### Phase 1 — ASP.NET Core Web API + SQL Server
**Time:** 3–4 days

**Learn**
- REST API design, dependency injection, DTOs, validation
- EF Core, migrations, relationships, transactions
- Configuration and environment-specific settings
- Async code, logging, exception handling, Swagger/OpenAPI

**Build**
- [ ] `GET /api/products`
- [ ] `GET /api/products/{id}`
- [ ] `POST /api/orders`
- [ ] `GET /api/orders/{id}`
- [ ] `GET /api/orders` with pagination
- [ ] Validate product availability, quantity, and customer details.
- [ ] Save order and items in a transaction.
- [ ] Return an order ID and `Pending` status.

**Data model**
- `Product`: ID, name, price, stock, active
- `Order`: ID, customer email, created time, status, total
- `OrderItem`: ID, order ID, product ID, quantity, unit price
- `IntegrationLog`: ID, order ID, correlation ID, status, details, timestamp

**Deliverable:** Working local API backed by SQL Server and tested through Swagger.

### Phase 2 — Azure App Service deployment
**Time:** 1–2 days

**Learn**
- App Service hosting, publish profiles, app settings
- Connection strings, deployment slots concepts, environment configuration
- Basic cloud troubleshooting and logs

**Build**
- [ ] Review current free hosting options and pricing.
- [ ] Deploy the API if a suitable free/low-cost option is available in your account and region.
- [ ] Configure settings outside source code.
- [ ] Test endpoints and inspect application logs.
- [ ] Keep local SQL as the initial database; don't expose local SQL Server publicly.

**Deliverable:** Cloud-hosted API, or documented local alternative if free hosting isn't available.

### Phase 3 — Azure Functions (C#)
**Time:** 2–3 days

**Learn**
- Function triggers and bindings
- .NET isolated worker, dependency injection, configuration
- HTTP and queue-triggered Functions
- Local debugging and deployment

**Build**
- [ ] Create a Function that processes an order.
- [ ] Move business processing into a service shared/tested independently from the Function entry point.
- [ ] Simulate payment and inventory checks.
- [ ] Add success, rejected, and retryable failure outcomes.
- [ ] Run Functions locally using Core Tools.
- [ ] Deploy one Function to Azure and check the plan's cost/limits.

**Deliverable:** Background processor that does not block the API request.

### Phase 4 — Azure Service Bus
**Time:** 3–4 days

**Learn**
- Queues, producers, consumers, message contracts
- Peek-lock, message completion, retries and dead-letter queues
- At-least-once delivery and idempotent processing
- Correlation IDs and reliable event publishing

**Build**
- [ ] Define an `OrderSubmitted` message contract.
- [ ] Publish the message after an order is accepted.
- [ ] Implement reliable publishing (learn the transactional outbox pattern).
- [ ] Consume messages using a queue-triggered Function.
- [ ] Simulate a payment API timeout and temporary outage.
- [ ] Configure retries and inspect dead-letter messages.
- [ ] Prevent duplicate processing using an idempotency key/order state check.
- [ ] Track each order through API, queue, Function, and result.

**Local practice**
- [ ] Run the Microsoft Service Bus emulator in Docker for local development.
- [ ] Understand emulator limitations; validate cloud-specific behavior against a real Azure namespace before relying on it.

**Deliverable:** Reliable asynchronous order processing with retry, dead-letter handling, and duplicate protection.

### Phase 5 — Azure Key Vault and Managed Identity
**Time:** 1–2 days

**Learn**
- Secret storage and rotation
- Managed Identity and Microsoft Entra ID
- Azure RBAC and least privilege
- Local developer credentials vs deployed identity

**Build**
- [ ] Store a mock external API secret in Key Vault.
- [ ] Enable Managed Identity for a cloud component.
- [ ] Grant only the permissions needed to read the secret.
- [ ] Retrieve the secret through Azure SDK configuration.
- [ ] Remove secrets from source code and committed settings.
- [ ] Document secret rotation and access troubleshooting.

**Deliverable:** Cloud component uses a secret securely without hardcoding credentials.

### Phase 6 — Azure Logic Apps
**Time:** 2 days

**Learn**
- Triggers, actions, conditions, branching
- HTTP / Service Bus connectors
- Workflow run history, retry policy, failure paths

**Build**
- [ ] Create an order-completed notification workflow.
- [ ] Trigger it from an HTTP endpoint or supported event integration.
- [ ] Add success and failure branches.
- [ ] Send a test notification using a connector available to your account.
- [ ] Inspect workflow history and troubleshoot a failed action.
- [ ] Compare low-code orchestration in Logic Apps with code-first Function workflows.

**Deliverable:** Independently monitored notification workflow.

### Phase 7 — Application Insights and Azure Monitor
**Time:** 1–2 days

**Learn**
- Structured logging, metrics, traces, dependencies
- Correlation and distributed tracing
- Failure investigation, dashboards, alerts

**Build**
- [ ] Instrument API and Functions where supported.
- [ ] Log order ID and correlation ID, avoiding secrets and personal data.
- [ ] Track processing duration, failures, and dependency latency.
- [ ] Inspect exceptions and dependency failures.
- [ ] Create a basic dashboard or alert if supported by the selected tier.

**Deliverable:** End-to-end observability for one order.

### Phase 8 — Azure Storage (optional)
**Time:** 1–2 days

**Learn**
- Blob Storage, containers, upload/download patterns
- SAS vs identity-based access
- Storage SDK and lifecycle concepts

**Build**
- [ ] Generate an order receipt or report locally.
- [ ] Upload it to Blob Storage.
- [ ] Store the blob reference against the order.
- [ ] Secure access and test retrieval.
- [ ] Avoid public containers for customer files.

**Deliverable:** Secure cloud storage for order receipts or reports.

### Phase 9 — Testing and reliability
**Time:** 2–3 days

- [ ] Unit test business rules and validation.
- [ ] Integration test SQL persistence.
- [ ] Test duplicate message delivery.
- [ ] Test timeout, malformed message, and dependency outage.
- [ ] Test dead-letter recovery.
- [ ] Test failure between DB commit and message publication.
- [ ] Document recovery procedures and expected status transitions.

**Deliverable:** Tested system with predictable failure and recovery behavior.

### Phase 10 — CI/CD and Infrastructure as Code
**Time:** 3 days

**Learn**
- Git workflow, build/test pipeline, deployment stages
- Pipeline secrets and service connections
- Bicep resource definitions and parameters

**Build**
- [ ] Create a pipeline in Azure DevOps or GitHub Actions.
- [ ] Restore, build, and test the solution.
- [ ] Publish build artifacts.
- [ ] Deploy API or Function if hosting is available.
- [ ] Keep credentials out of pipeline YAML and source control.
- [ ] Create Bicep for a resource group or a small set of Azure resources.
- [ ] Document manual setup and deployment as a fallback.

**Deliverable:** Repeatable CI/CD and Infrastructure as Code.

## 5. Suggested 6-week schedule

| Week | Focus | Result |
|---|---|---|
| 1 | ASP.NET Core + SQL Server + tests | Local order API |
| 2 | App Service + Azure Functions | API deployed, background processor |
| 3 | Service Bus | Async messaging and retries |
| 4 | Key Vault + Managed Identity + Logic Apps | Secure workflow and notifications |
| 5 | Application Insights + Storage + reliability testing | Observable and resilient app |
| 6 | CI/CD + Bicep + documentation | Portfolio-ready project |

Adjust the schedule based on available study hours. Prioritize Functions, Service Bus, Key Vault, and monitoring for Azure integration roles.

## 6. Free and local-first strategy

Use local resources for the initial learning loop:
- SQL Server already installed on your machine
- Azure Functions Core Tools for local Function execution
- Service Bus emulator in Docker for local queue testing
- Mock payment API rather than a real payment gateway
- Local configuration / user secrets for development
- Azure free-trial credit only for selected cloud deployment exercises

Before creating resources, check:
- Current Azure free account terms and remaining credit
- Service availability in your region
- Selected SKU and whether it is covered by the trial
- Dependent resources that may incur charges
- Resource cleanup after each practice session

**Important:** Free trial credit is not the same as a permanent free tier. Budget alerts do not automatically cap spending. Delete unused resources and review Cost Management regularly.

## 7. Portfolio acceptance criteria

The project is complete when you can:
- [ ] Create and query orders through a REST API.
- [ ] Persist data using EF Core and SQL Server.
- [ ] Publish and consume a Service Bus message.
- [ ] Process an order with an Azure Function.
- [ ] Handle retries, dead-letter messages, and duplicate delivery.
- [ ] Retrieve a secret securely using Key Vault and Managed Identity.
- [ ] Orchestrate a notification with Logic Apps.
- [ ] Trace a request using Application Insights.
- [ ] Build and test automatically in CI/CD.
- [ ] Provision at least one resource using Bicep.
- [ ] Explain the architecture, failure handling, security, and cost trade-offs.

## 8. Official documentation

- Azure free account: https://azure.microsoft.com/free/
- Azure pricing calculator: https://azure.microsoft.com/pricing/calculator/
- .NET support policy: https://dotnet.microsoft.com/platform/support/policy/dotnet-core
- ASP.NET Core Web API: https://learn.microsoft.com/aspnet/core/web-api/
- Azure Functions .NET isolated worker: https://learn.microsoft.com/azure/azure-functions/dotnet-isolated-process-guide
- Azure Functions local development: https://learn.microsoft.com/azure/azure-functions/functions-develop-local
- Azure Service Bus: https://learn.microsoft.com/azure/service-bus-messaging/
- Service Bus emulator: https://learn.microsoft.com/azure/service-bus-messaging/overview-emulator
- Azure Key Vault: https://learn.microsoft.com/azure/key-vault/
- Managed Identity: https://learn.microsoft.com/azure/identity/managed-identities-overview
- Logic Apps: https://learn.microsoft.com/azure/logic-apps/
- Application Insights: https://learn.microsoft.com/azure/azure-monitor/app/app-insights-overview
- Azure Storage: https://learn.microsoft.com/azure/storage/
- Azure Pipelines: https://learn.microsoft.com/azure/devops/pipelines/
- Bicep: https://learn.microsoft.com/azure/azure-resource-manager/bicep/

**End goal:** A working, documented .NET cloud application that demonstrates Azure serverless compute, messaging, orchestration, secrets management, monitoring, storage, deployment, and reliability patterns.
