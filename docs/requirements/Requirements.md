# Enterprise Payment Platform Requirements

## 1. Purpose

Provide a reusable Payment API for retrieving available payment
methods, initiating checkout, and obtaining payment outcomes.

The API supports multiple businesses and is consumed by the
Enterprise Transaction Platform.

Development begins with a simulated provider, followed by
integration with one provider sandbox.

## 2. Responsibilities

| Component | Responsibility |
|---|---|
| Consuming business | Orders, prices, instalments, balances, and business policies |
| Transaction API | Transaction records, transaction rules, and payment coordination |
| Payment API | Payment methods, provider operations, and operational payment-attempt state |
| Provider | Collect payment and confirm its outcome |
| Demo application | Payment selection dialog, checkout navigation, and result display |

Business applications communicate with Transaction.
Transaction communicates with Payment.

Transaction integration and the demo application are delivered
in their respective repositories.

## 3. Available Payment Methods

The API accepts BusinessId and returns the payment methods
enabled for that business and supported by its configured provider.

Initial methods are Card and Instant EFT.

Each method includes the following fields.

| Field | Purpose |
|---|---|
| Code | Identify the payment method |
| DisplayName | Provide a customer-facing method name |

The consuming application uses this response to present
payment choices.

## 4. Initiate Payment

The API accepts the following fields.

| Field | Purpose |
|---|---|
| BusinessId | Identify the business and its payment configuration |
| TransactionId | Link the payment to the transaction record |
| PaymentAttemptId | Identify an individual payment attempt |
| Amount | Amount to collect |
| Currency | Currency to collect |
| PaymentMethod | Customer's selected method |
| ReturnUrl | Destination after provider checkout |

After successful checkout creation, the API returns the
following fields.

| Field | Purpose |
|---|---|
| PaymentAttemptId | Correlate the response with the attempt |
| ProviderPaymentReference | Identify the payment at the provider |
| CheckoutUrl | Location where payment is completed |
| Status | Current payment outcome |

Creating checkout leaves the payment Pending.

Requests must specify a positive amount, supported currency,
enabled payment method, and allowed return URL.

## 5. Obtain Payment Outcome

The API accepts BusinessId and PaymentAttemptId.

The response contains the following fields.

| Field | Purpose |
|---|---|
| PaymentAttemptId | Identify the attempt |
| ProviderPaymentReference | Identify the provider payment when available |
| Status | Pending, Succeeded, Failed, or Cancelled |
| FailureCode | Optional payment failure code |
| FailureMessage | Optional caller-appropriate failure description |

Transaction retrieves the outcome and records the corresponding
transaction status.

An unknown attempt returns an appropriate error.

Provider communication errors remain distinguishable from
confirmed failed payments.

## 6. Confirmation

Success requires provider confirmation matching the expected
payment reference, amount, and currency.

An unresolved outcome remains Pending.

Customer return navigation alone cannot establish success.

Verified provider notifications and provider status queries
supply payment confirmation.

## 7. Repeated Requests

BusinessId and PaymentAttemptId identify a unique attempt.

Repeated initiation requests with matching details reuse the
existing attempt.

Conflicting details for the same attempt are rejected.

Concurrent requests must avoid duplicate provider initiation.

If submission times out, the existing attempt must be resolved
before another collection is initiated for that attempt.

## 8. New Attempts

Transaction determines whether another attempt is permitted
after a confirmed unsuccessful payment.

Each new attempt receives a distinct PaymentAttemptId.

Payment preserves the correlation needed to interact with
the provider for each attempt.

## 9. Business Context

BusinessId is required for available methods, initiation,
and outcome requests.

The caller must be authorised for the business context it supplies.

Payment attempts and provider references are resolved within
that context.

Payment configuration identifies enabled methods, merchant
settings, and allowed return URLs.

## 10. Persistence

Payment retains the operational information required for
provider correlation, repeated requests, concurrency control,
and unresolved submissions.

Transaction owns transaction records and transaction rules.

Payment persistence uses SQL Server, Dapper, and stored procedures,
as defined in Solution_Architecture.md.

## 11. Follow-up Payment Operations

Cancellation and full refunds are agreed capabilities to be
planned after the core payment operations work.

The consuming business decides whether the operation is allowed.
Transaction validates and records the request.
Payment performs the supported provider operation and returns
its outcome.

V1 refunds cover the full amount of an individual successful payment.

## 12. Engineering Requirements

- Target .NET 10.
- Use Enterprise.Security for service authentication and authorisation.
- Use Enterprise.Observability for logging, tracing, and correlation.
- Return consistent ProblemDetails errors.
- Support cancellation tokens for asynchronous operations.
- Keep credentials outside source control.
- Keep provider-specific formats inside provider implementations.
- Validate enabled configuration at startup.
- Keep diagnostics free of sensitive payment details.

## 13. Payment API Acceptance Criteria

- Two fictional businesses expose different enabled methods.
- Both Card and Instant EFT initiation can be tested.
- Checkout creation returns the agreed response fields.
- Pending, Succeeded, Failed, and Cancelled outcomes can be exercised.
- Matching repeated requests reuse the existing attempt.
- Conflicting details are rejected.
- Concurrent requests avoid duplicate collections.
- Attempts are accessed only within an authorised business context.
- Unresolved submissions remain recoverable.
- Provider communication errors do not establish payment failure.
- Success requires matching provider confirmation.
- Provider notifications are verified during sandbox integration.
- Correlation is available across API and provider operations.

## 14. External Integration Verification

Separate implementation plans verify the complete customer cycle.

Transaction integration verifies payment coordination and
transaction outcome recording.

The demo application verifies method selection, checkout
navigation, return handling, and result display.

One provider sandbox subsequently exercises the same API contracts.