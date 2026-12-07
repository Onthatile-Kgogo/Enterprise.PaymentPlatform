# Engineering Guidelines

## 1. Purpose

Define the implementation conventions for Enterprise.PaymentPlatform.

Follow Requirements.md and Solution_Architecture.md when making changes.

## 2. Technology

- .NET 10 and ASP.NET Core controllers.
- SQL Server with Dapper and stored procedures.
- xUnit.
- Enterprise.Security for authentication and authorisation.
- Enterprise.Observability for logging, tracing, and correlation.

## 3. Responsibilities

- Consuming businesses own financial and order rules.
- Transaction owns transaction records and payment coordination.
- Payment owns provider interaction and operational payment-attempt state.
- The separate demo application owns checkout screens and navigation.

## 4. Project Dependencies

Follow the references defined in Solution_Architecture.md.

Controllers delegate to Application handlers.
Application defines provider and persistence interfaces.
Infrastructure implements those interfaces.
Api registers implementations through dependency injection.
Contracts contains public request models, response models, and enums.

## 5. Coding Conventions

- Use descriptive names and standard C# naming conventions.
- Use constructor injection.
- Keep methods focused and straightforward.
- Reuse existing logic where appropriate.
- Enable nullable reference types.
- Use decimal for monetary amounts.
- Store timestamps in UTC.
- Pass cancellation tokens through asynchronous operations.
- Keep provider-specific models inside Infrastructure.
- Keep each change focused on its PR.

## 6. Validation and Configuration

Validate identifiers, positive amounts, supported currencies,
enabled methods, and allowed return URLs before provider submission.

Authorise callers for the business context they supply.

Bind configuration through options and validate enabled features
at startup without requiring external provider connectivity.

Keep credentials in user secrets, environment variables,
or the hosting environment's secret mechanism.

Commit configuration examples using placeholder credentials.

## 7. Persistence

Use Dapper, parameterised commands, and stored procedures.

Keep connections short-lived and provider calls outside
database transactions.

Enforce unique payment-attempt keys in the database.
Coordinate concurrent requests through persisted state.
Preserve unresolved submissions for reconciliation.

Maintain scripts under database/Tables and database/storedProcs.
Document deployment order in database/database.sql.

## 8. Provider Operations

Implement provider interactions through IPaymentProvider.

Translate provider statuses and errors into application outcomes.

Repeated requests must reuse the same payment attempt safely.
Conflicting details must be rejected.

Resolve uncertain submissions before initiating another collection.
Automatic initiation retries require provider idempotency or
a verified reconciliation mechanism.

Keep retries bounded and appropriate to the operation.

## 9. Errors and Observability

Use ProblemDetails and stable application error codes.
Handle unexpected exceptions centrally.

Distinguish confirmed payment failures from communication failures.

Include correlation and relevant business, transaction, attempt,
and provider references in diagnostics.

Exclude credentials, card details, bank login details,
and sensitive provider payloads from logs.

## 10. Testing

Use xUnit and tests appropriate to the changed behaviour.

Cover the following scenarios as their implementations are added.

- Request and configuration validation.
- Different enabled methods for two fictional businesses.
- Authorised business-context access.
- Repeated and concurrent initiation requests.
- Conflicting request details.
- Unresolved provider submissions.
- Pending, Succeeded, Failed, and Cancelled outcomes.
- Stored procedures and persistence constraints.
- Verified provider notifications.

Use the simulated adapter for repeatable tests.
Use SQL Server integration tests for persistence behaviour.
Document dependencies and instructions for integration tests.

## 11. Git Workflow

- Create feature branches from development.
- Target feature PRs at development.
- Promote reviewed releases from development to main.
- Use descriptive branch names.
- Use PR titles following PR #N — Title.
- Review changes before staging and committing.

## 12. PR Checks

- Build the solution in Release configuration.
- Run relevant tests.
- Run git diff --check.
- Review the staged diff.
- Update documentation for changed behaviour.
- Include deployment instructions for database changes.
- Report actual validation results and any unverified checks.

## 13. Scope Management

Keep changes aligned with the Payment API responsibilities.

Update requirements and architecture when agreed behaviour changes.

Maintain Transaction integration and demo application work
in their respective repositories.