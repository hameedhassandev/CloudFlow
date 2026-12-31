<!--
Sync Impact Report
- Version change: template 0.0.0 -> 1.0.0
- Modified principles: none (initial constitution)
- Added sections: Core Principles, Technology and Security Constraints,
  Development and Delivery Workflow
- Removed sections: none
- Follow-up TODOs: none
-->

# CloudFlow Constitution

## Core Principles

### I. Incremental, Local-First Architecture
The solution MUST use the simple layered structure defined in the Azure capability plan:
API, application, domain, infrastructure, contracts, and an independently testable
Functions processor. Infrastructure abstractions MUST be added only when they enable
testing or infrastructure replacement. Azure resources MUST be introduced in roadmap
order; the project MUST remain runnable locally without Azure dependencies.

### II. Reliable Asynchronous Processing
Order acceptance MUST publish a durable `OrderSubmitted` message through a transactional
outbox or an equally reliable mechanism. Queue consumers MUST be idempotent and tolerate
at-least-once delivery. Processing MUST provide explicit retry, dead-letter, timeout,
malformed-message, and duplicate-delivery outcomes. Status transitions and recovery
procedures MUST be deterministic and documented.

### III. Security and Least Privilege
Secrets MUST never be committed to source control or embedded in application settings
for deployment. Cloud deployments MUST use Key Vault and Managed Identity where Azure
resources support them. Azure identities MUST receive only the permissions required for
their operation. External customer files MUST remain in private storage, and logs MUST
exclude secrets and unnecessary personal data.

### IV. Test-Driven Reliability and Integration Coverage
Business rules and validation MUST have unit tests. SQL persistence, message contracts,
duplicate delivery, dependency outages, timeout, malformed messages, dead-letter recovery,
and commit-versus-publish failure scenarios MUST have integration or focused reliability
tests. Tests MUST fail for the behavior they protect before the implementation is changed
where a test-first workflow is practical.

### V. Observable, Cost-Conscious Delivery
API and Functions workflows MUST emit structured logs and distributed traces with order
and correlation identifiers. Failures, processing duration, and dependency latency MUST
be measurable. Every cloud exercise MUST verify regional availability, SKU cost, budget,
and cleanup requirements before provisioning. Unused resources MUST be deleted and
tagged for cost ownership.

## Technology and Security Constraints

The primary implementation target MUST remain .NET 8 for existing local code and .NET 10
LTS for new supported portfolio and deployment work. New Azure Functions MUST use the
isolated worker model. EF Core and SQL Server MUST be used for local persistence until a
documented requirement justifies a replacement. Local development MUST prefer SQL Server,
Azure Functions Core Tools, the Service Bus emulator, mock dependencies, and user secrets.

Infrastructure changes MUST be reviewed for availability, pricing, security, and cleanup
impact. Bicep MUST be used for repeatable Azure infrastructure where provisioning is in
scope. CI/CD MUST restore, build, and test the solution before deploying. Pipeline
credentials MUST use approved service connections or identities rather than source-controlled
secrets.

## Development and Delivery Workflow

Implementation MUST follow acceptance criteria and roadmap phases. Work SHOULD produce small,
reviewable increments that preserve existing behavior and add tests for newly introduced
behavior. Pull requests and reviews MUST verify architectural fit, test coverage, security,
observability, cost, and documented recovery behavior.

Roadmap items MUST produce their stated deliverable or a recorded local alternative. Azure
deployment is not a prerequisite to validating application behavior when the plan explicitly
allows a local substitute. Documentation MUST explain architecture decisions, failure
handling, security, cost trade-offs, and manual setup fallback procedures.

## Governance

This constitution governs repository practices and supersedes informal implementation
preferences. Amendments MUST document the changed principle or constraint, the semantic
version impact, migration requirements, and the ratification date. A MAJOR change removes
or redefines an existing principle incompatibly. A MINOR change adds or materially expands
a principle or section. A PATCH change clarifies guidance without changing its meaning.

All specifications, plans, tasks, implementations, and reviews MUST verify compliance with
these principles. Any justified exception MUST be documented in the relevant plan or decision
record, including risk, owner, and removal or remediation condition.

**Version**: 1.0.0 | **Ratified**: 2026-12-31 | **Last Amended**: 2026-12-31
