# Enterprise Payment Platform

A reusable .NET 10 Payment API for retrieving available payment
methods, initiating provider checkout, and obtaining payment outcomes.

The API supports multiple businesses and integrates with
Enterprise.TransactionPlatform.

## Project Status

The solution foundation and documentation are being established.

Payment operations, provider adapters, security integration,
and persistence will be implemented through the planned PRs.

## Responsibilities

| Component | Responsibility |
|---|---|
| Consuming business | Orders, pricing, instalments, balances, and business policies |
| Transaction API | Transaction records, transaction rules, and payment coordination |
| Payment API | Payment methods, provider interaction, and operational attempt state |
| Payment provider | Collect payment and confirm its outcome |
| Demo application | Checkout dialog, navigation, and result display |

Business applications access payment capabilities through
the Transaction API.

Transaction integration and the demo application are maintained
in their respective repositories.

## Planned Capabilities

- Business-specific payment method availability.
- Card and Instant EFT checkout initiation.
- Payment outcome retrieval.
- Safe handling of repeated initiation requests.
- Provider notification verification.
- Service authentication and authorisation.
- Structured logging, tracing, and correlation.
- Simulated provider support followed by one provider sandbox.

Cancellation and full refunds follow the core payment flow.

## Technology

- .NET 10 and ASP.NET Core.
- SQL Server.
- Dapper and stored procedures.
- xUnit.
- Enterprise.Security.
- Enterprise.Observability.

## Repository Structure

| Path | Contents |
|---|---|
| src/Enterprise.Payment.Api | Controllers, middleware, and dependency registration |
| src/Enterprise.Payment.Application | Payment handlers, validation, and interfaces |
| src/Enterprise.Payment.Infrastructure | Provider adapters and persistence |
| src/Enterprise.Payment.Contracts | Public requests, responses, and enums |
| tests/Enterprise.Payment.Tests | Automated tests |
| database/Tables | Table scripts |
| database/storedProcs | Stored procedures |
| database/database.sql | Database setup and deployment sequence |
| docs/requirements | Payment requirements |
| docs/architecture | Architecture and engineering conventions |
| docs/planning | Implementation sequence and completion checks |

## Prerequisites

- .NET 10 SDK.
- Git.
- SQL Server when payment persistence is implemented.

Provider sandbox credentials will be required during the
external provider integration phase.

## Build

Run from the repository root.

```powershell
dotnet restore .\Enterprise.PaymentPlatform.slnx
dotnet build .\Enterprise.PaymentPlatform.slnx -c Release --no-restore
```

## Tests

Run automated tests using the following command.

```powershell
dotnet test .\Enterprise.PaymentPlatform.slnx -c Release
```

The foundation initially contains an empty test project.
Meaningful tests are added alongside implemented behaviour.

SQL integration test setup will be documented when persistence
is introduced.

## Run the API

```powershell
dotnet run --project .\src\Enterprise.Payment.Api
```

Use the listening URL printed by the application.

During foundation setup, payment endpoints are still to be
implemented. The generated startup exposes the OpenAPI document
at /openapi/v1.json when running in Development.

## Configuration

Business payment configuration, provider settings, and persistence
settings will be documented alongside their implementation.

Store local secrets in user secrets or environment variables.
Use the hosting environment's secret mechanism when deployed.

## Documentation

- [Requirements](docs/requirements/Requirements.md)
- [Solution architecture](docs/architecture/Solution_Architecture.md)
- [Engineering guidelines](docs/architecture/ENGINEERING.md)
- [Implementation plan](docs/planning/Implementation_Plan.md)

## Development Workflow

Feature branches are created from development and reviewed
through PRs targeting development.

Reviewed releases are promoted from development to main.

Follow the engineering guidelines and the acceptance checks
for the current PR.

## License

Licensed under the [MIT License](LICENSE).