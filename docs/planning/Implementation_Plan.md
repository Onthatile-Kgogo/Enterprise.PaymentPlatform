# Implementation Plan

## 1. Objective

Build a reusable Payment API that exposes available payment methods,
initiates provider checkout, and obtains payment outcomes.

The Transaction API consumes these capabilities.

Development begins with a simulated provider adapter.
One external provider sandbox follows.

## 2. Repository Responsibilities

This repository contains the following payment components.

- Payment API endpoints and contracts.
- Payment application handlers and validation.
- Business payment configuration.
- Provider integration interfaces and adapters.
- Operational payment-attempt persistence.
- Security and observability integration.
- Payment tests and documentation.

Transaction API integration is implemented in
Enterprise.TransactionPlatform.

The checkout dialog and customer-facing flow are implemented
in a separate demo application.

## 3. PR #1 — Solution Foundation and Documentation

Branch: feature/pr1-foundation
Target: development

### Deliverables

- .NET 10 solution and project references.
- Api, Application, Infrastructure, and Contracts projects.
- xUnit test project.
- Generated examples removed.
- Database and documentation folders.
- Requirements, architecture, engineering, and implementation documents.
- Root README with project purpose and build instructions.

### Completion Checks

- Release build succeeds.
- Documentation reflects the Payment API's responsibilities.
- Project references match the architecture.
- git diff --check passes.

## 4. PR #2 — Payment Contracts and Configuration

### Deliverables

- Payment method and status enums.
- Available-methods contracts.
- Payment-initiation contracts.
- Payment-outcome contracts.
- IPaymentProvider and IPaymentAttemptStore interfaces.
- Business payment configuration and validation.
- Configuration examples for two fictional businesses.

### Completion Checks

- Contracts include the agreed identifiers and fields.
- Enabled payment methods can differ between businesses.
- Invalid enabled configuration fails startup validation.
- Validation requires no external provider connection.
- Relevant tests pass.

## 5. PR #3 — Payment Persistence and Simulated Provider

### Deliverables

- Payment-attempt table and stored procedures.
- Database deployment instructions.
- Dapper payment-attempt store.
- Simulated provider adapter with configurable test outcomes.
- Available-methods, initiation, and outcome handlers.
- API controllers.
- Request validation and ProblemDetails error handling.

### Completion Checks

- Card and Instant EFT initiation can be exercised through the API.
- Businesses receive their enabled payment methods.
- Disabled methods are rejected.
- Attempts are resolved within the correct business context.
- Matching repeated requests reuse the existing attempt.
- Conflicting details are rejected.
- Concurrent requests avoid duplicate provider initiation.
- Unresolved submissions remain recoverable.
- Pending, Succeeded, Failed, and Cancelled outcomes are tested.
- Provider errors remain distinct from confirmed payment failures.
- Relevant application and SQL integration tests pass.

## 6. PR #4 — Security and Observability

### Deliverables

- Enterprise.Security package integration.
- Authorised service access and business-context checks.
- Enterprise.Observability package integration.
- Request and provider-call correlation.
- Health checks and configuration guidance.

### Completion Checks

- Authentication and authorisation behaviour is verified.
- Callers access only permitted business contexts.
- Payment operations carry correlation information.
- Logs exclude credentials and sensitive payment details.
- Packaged dependencies work in the Payment API.

## 7. PR #5 — Provider Sandbox Integration

### Deliverables

- One external provider adapter.
- External sandbox credential configuration.
- Payment-method mapping.
- Checkout initiation and outcome retrieval.
- Verified provider notifications.
- Notification correlation and recovery through status queries.

### Completion Checks

- Supported sandbox payment methods are verified.
- Checkout initiation and outcome retrieval work through the API.
- Provider notifications are authenticated.
- Duplicate and delayed notifications preserve consistent state.
- Confirmed amount and currency match the payment attempt.
- Missed notifications can be recovered.
- Provider limitations are documented.

## 8. Follow-up Payment Operations

Cancellation and full refunds remain agreed payment capabilities.
Their contracts and implementation will be planned after the core
payment operations work.

The consuming business owns permission and policy.
Transaction coordinates and records the operation.
Payment performs the supported provider action.

## 9. Related Work

Separate implementation plans cover the following work.

- Transaction API integration.
- Demo application and checkout dialog.
- End-to-end demonstration across the applications.

## 10. Completion Definition

The core Payment API is complete when an authorised caller can
retrieve available methods, initiate checkout, and obtain a
confirmed outcome using the documented contracts.

These operations must work with the simulated adapter and the
selected provider sandbox.