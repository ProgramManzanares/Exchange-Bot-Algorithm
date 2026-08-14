# Architecture

This solution follows **Clean Architecture**: four projects, one dependency direction, business rules isolated from frameworks and I/O.

```text
src/
├── Exchanges.Domain/          no project references
├── Exchanges.Application/     → Domain
├── Exchanges.Infrastructure/  → Application, Domain
└── Exchanges.Presentation/    → Application, Infrastructure
tests/
└── Exchanges.Application.Tests/  → Application
```

## Layers

### Domain (`Exchanges.Domain`)

The core of the business model: entities, value objects, enums, and domain exceptions. It has **zero project references** — no ASP.NET Core, no EF Core, no HTTP clients, nothing outside the .NET base class library. This is what keeps business rules testable and reusable independent of how the app is hosted or which database or external API it talks to.

Currently minimal: `Common/BaseEntity.cs` (identity/equality for entities) and `Exceptions/DomainException.cs` (base type for domain-rule violations). `Entities/`, `ValueObjects/`, and `Enums/` are empty on purpose — no entities have been invented ahead of a real business need.

### Application (`Exchanges.Application`)

The use-case layer. It depends only on `Domain`, plus `Microsoft.Extensions.DependencyInjection.Abstractions` (needed to expose an `IServiceCollection` extension method — not a framework dependency in the ASP.NET Core sense).

`Abstractions/` holds interfaces that a use case needs but shouldn't implement itself — for example `IDateTimeProvider`, which lets the system clock be abstracted for testability. **Application defines the abstraction; it never implements it.** That's what lets Application stay ignorant of *how* a capability is fulfilled (HTTP call, database, system clock, file system, …), which in turn is what lets Infrastructure be swapped or extended without touching use-case code.

`Features/`, `DTOs/`, `Behaviors/`, `Exceptions/`, `Common/` are scaffolded and empty — they're where request/response DTOs, use-case handlers, and cross-cutting behaviors (e.g. validation, logging pipelines) will live once there's an actual use case to implement. No CQRS/MediatR pipeline has been added because there is no use case yet that needs one.

### Infrastructure (`Exchanges.Infrastructure`)

Implements the abstractions Application declares, and hosts everything that talks to the outside world. Depends on `Application` (to implement its interfaces) and `Domain` (transitively, and for any future persistence mapping).

- `Services/DateTimeProvider.cs` implements `IDateTimeProvider` using the real system clock — the concrete counterpart to the Application abstraction.
- `ExternalServices/Binance/` and `ExternalServices/Kraken/` contain the typed `HttpClient` wrappers (`BinanceClient`, `BinanceOrderBookClient`, `KrakenClient`) and their external-API DTOs and `JsonConverter`s, migrated as-is from the previous single-project layout. These are Infrastructure concerns, not Domain: they model *another system's* wire format, not this system's business concepts.
- `Persistence/`, `Repositories/`, `Configuration/` are scaffolded and empty, ready for EF Core / SQL Server / repository implementations once persistence is actually needed. None of that has been added yet — no `DbContext`, no EF Core package reference.
- `DependencyInjection/InfrastructureServiceCollectionExtensions.cs` exposes `AddInfrastructure(IServiceCollection, IConfiguration)`, which registers `IDateTimeProvider` and the exchange `HttpClient`s (binding their base URLs from configuration, exactly as the original `Program.cs` did).

### Presentation (`Exchanges.Presentation`)

An ASP.NET Core Web API and the solution's **Composition Root** — the one place that knows about every layer and wires them together. Depends on `Application` and `Infrastructure`.

`Program.cs` does the composition: `builder.Services.AddApplication()` and `builder.Services.AddInfrastructure(builder.Configuration)`, plus the ASP.NET Core plumbing (controllers, Swagger, Windows/Negotiate authentication). It intentionally stays thin — no business logic in `Program.cs`.

`Controllers/` holds thin controllers that inject either an Application abstraction (`HealthController` takes `IDateTimeProvider`) or an Infrastructure service directly (`BinanceController`, `KrakenController` take the exchange clients) and return the result. There is no use-case layer between them yet because there is no business logic to encapsulate — the controllers just proxy to an external API, same as before the restructuring. When a real use case appears (e.g. "compare best bid across exchanges"), it belongs in `Application/Features/`, and the controller should depend on that instead of calling Infrastructure directly.

### Tests (`Exchanges.Application.Tests`)

An xUnit project referencing only `Application`, proving the Application layer is testable in isolation. Contains one test verifying `AddApplication()` is wired correctly — a starting point, not a suite.

## Why this dependency direction

- **Domain depends on nothing** so business rules can be understood, changed, and tested without needing a database, a web server, or a network connection.
- **Application depends only on Domain** so use cases can orchestrate business rules while staying ignorant of *how* data gets persisted or fetched — it only knows the abstractions it defines.
- **Infrastructure depends on Application (and Domain)** because implementing an abstraction requires knowing its contract. Infrastructure is replaceable: swapping Binance's REST client for a WebSocket client, or adding a SQL Server repository, means writing new Infrastructure code, not touching Application or Domain.
- **Presentation depends on Application and Infrastructure** because, as the Composition Root, it must be able to construct the object graph (which requires knowing concrete Infrastructure types for DI registration) while ideally routing business operations through Application. Presentation must never contain business logic — it validates input, calls into the appropriate layer, and shapes the HTTP response.

## Request flow

```text
HTTP Request
     ↓
Presentation        (Controller — parses the request, calls a service)
     ↓
Application         (abstraction, e.g. IDateTimeProvider — defines *what* is needed)
     ↓
Domain               (entities/rules the use case operates on, when applicable)
     ↑
Infrastructure       (concrete implementation, e.g. DateTimeProvider — provides *how*)
```

This diagram shows responsibility and dependency direction, not literal call order: a controller resolves an `Application` interface via dependency injection, but at runtime that interface is backed by an `Infrastructure` implementation. Application never references Infrastructure directly — the DI container, wired up in Presentation's `Program.cs`, is what connects the abstraction to its implementation. `GET /api/health` demonstrates exactly this: the controller depends on `IDateTimeProvider` (Application), which is satisfied at runtime by `DateTimeProvider` (Infrastructure).

`BinanceController` and `KrakenController` currently take a shortcut around this — they call Infrastructure's exchange clients directly, because there is no business logic yet to justify an Application-layer use case in between (see Presentation section above).
