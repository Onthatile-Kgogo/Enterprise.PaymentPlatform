# Enterprise Payment Platform Architecture

## 1. Purpose

Define the structure and responsibilities used to implement
the agreed payment checkout cycle.

## 2. System Responsibilities

| Component | Responsibility |
|---|---|
| Business application | Own business rules and display checkout |
| Transaction API | Record transactions, coordinate attempts, and record outcomes |
| Payment API | Initiate provider payments and obtain outcomes |
| Provider | Process payment and confirm its outcome |

The business application accesses payment capabilities through
the Transaction API.

## 3. Solution Projects

| Project | Responsibility |
|---|---|
| Enterprise.Payment.Api | Controllers, HTTP mapping, dependency registration, and middleware |
| Enterprise.Payment.Application | Payment use cases, validation, and integration interfaces |
| Enterprise.Payment.Infrastructure | Provider adapters, persistence, and configuration implementations |
| Enterprise.Payment.Contracts | Request models, response models, and public enums |
| Enterprise.Payment.Tests | Tests for application behaviour and infrastructure integration |

## 4. Project References

| Project | References |
|---|---|
| Api | Application, Infrastructure, Contracts |
| Application | Contracts |
| Infrastructure | Application |
| Contracts | None |
| Tests | Application, Infrastructure, Contracts |

Controllers delegate work to Application handlers.
Infrastructure implements interfaces defined in Application.
Api selects and registers those implementations.

The test project may reference Api when HTTP integration tests
are introduced.

## 5. Application Operations

Application contains handlers for the following operations.

- Get available payment methods.
- Initiate payment.
- Get payment outcome.

Handlers validate requests, resolve business payment configuration,
and coordinate the provider and payment-attempt store.

## 6. Provider Boundary

An IPaymentProvider interface defines the provider operations
required by the application.

- Get supported payment methods.
- Initiate checkout.
- Obtain payment outcome.

Infrastructure contains the implementations.

- SimulatedPaymentProvider for local development and testing.
- One external provider adapter for the sandbox phase.

Provider-specific payloads, authentication, status codes, and
errors are translated inside the adapter.

The configured implementation is selected through dependency
injection. Business configuration supplies its merchant settings
and enabled payment methods.

## 7. Business Configuration

Each configured business has the following settings.

- BusinessId.
- Enabled payment methods.
- Provider merchant configuration.
- Allowed checkout return URLs.

Available methods are the intersection of the business's enabled
methods and the provider's supported methods.

Configuration is loaded through validated options.
Credentials are supplied through external configuration.

Two fictional businesses will be configured during testing.

## 8. Payment-Attempt Persistence

Transaction owns transaction records and transaction rules.

Payment stores the operational information needed to correlate
provider calls and safely resolve repeated requests.

The payment-attempt record contains the following information.

- BusinessId.
- TransactionId.
- PaymentAttemptId.
- Requested amount and currency.
- Selected payment method.
- Return URL.
- Provider payment reference when available.
- Checkout URL when available.
- Initiation state.
- Last confirmed provider outcome.
- Creation and update timestamps.

Initiation state distinguishes an attempt being submitted,
an attempt accepted by the provider, and an unresolved submission.

A provider outcome remains separate from an infrastructure error.

SQL Server stores payment-attempt data.
Infrastructure accesses it through Dapper and stored procedures.
Application depends on an IPaymentAttemptStore interface.

Database scripts are kept under database/Tables and
database/storedProcs. database/database.sql documents or performs
the deployment sequence.

## 9. Repeated Requests and Concurrency

BusinessId and PaymentAttemptId form a unique attempt key,
enforced by the database.

The attempt is durably recorded before provider initiation.
Concurrent requests must coordinate through the stored attempt.

A repeated request with matching details reuses the existing
attempt and checkout details when available.

Conflicting details are rejected.

PaymentAttemptId is sent as the provider idempotency key where
supported. Otherwise, the provider adapter must establish a
safe reference lookup or reconciliation approach.

A timeout after submission leaves initiation unresolved.
The application resolves that attempt with the provider before
submitting another collection.

The database and provider call cannot share a local transaction.
The implementation must account for failure between those steps.

## 10. Payment Outcome Flow

The first demo uses status polling.

1. The application asks Transaction for the payment status.
2. Transaction requests the attempt outcome from Payment.
3. Payment obtains the provider outcome.
4. Payment updates its operational attempt record.
5. Transaction records the resulting transaction status.
6. The application displays the result.

Pending represents an attempt whose payment outcome is unresolved.

Provider communication errors produce a retryable API error.
They do not establish that the customer payment failed.

Provider notifications will be added with the sandbox adapter.
The adapter verifies notification authenticity and correlates
the provider reference with the stored attempt.

Polling remains available to recover missed notifications.
Repeated or delayed notifications must be handled consistently.

## 11. Checkout Navigation

The application displays methods obtained through Transaction.

After the customer selects a method, Transaction requests checkout
from Payment and passes the checkout details to the application.

The application opens the checkout URL.

The return URL must match the allowed URLs for the business.
Returning from checkout prompts a status check through Transaction.

The confirmed provider outcome determines the result shown.

## 12. Security and Observability

Enterprise.Security authenticates and authorises service calls.

The Transaction service is authorised for the business context
it supplies. BusinessId alone does not establish access.

Provider callbacks use the provider's verification mechanism.

Enterprise.Observability supplies logging, tracing, and correlation
across Transaction and Payment.

Logs include business, transaction, attempt, and provider references
where appropriate. Credentials and payment instrument details
are excluded from logs.

## 13. API Behaviour

Controllers translate application results into HTTP responses.

Errors use ProblemDetails with stable application error codes.

Asynchronous operations accept cancellation tokens.
A cancelled HTTP request does not prove that a provider operation
was cancelled.

Payment outcomes exposed by the contracts are Pending, Succeeded,
Failed, and Cancelled.

Transaction maps those outcomes to its own supported statuses.
That mapping will be reviewed during Transaction integration.

## 14. Implementation Sequence

1. Establish solution structure and documentation.
2. Add contracts, provider interfaces, and configuration validation.
3. Implement attempt persistence and the simulated payment flow.
4. Integrate Security and Observability packages.
5. Review and integrate the Transaction API.
6. Build the checkout dialog and exercise two simulated businesses.
7. Add one provider sandbox adapter and verified notifications.
8. Add cancellation and full refunds after the checkout cycle works.