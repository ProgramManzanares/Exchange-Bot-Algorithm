# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

An ASP.NET Core 8 Web API built on Clean Architecture (Domain/Application/Infrastructure/Presentation), currently exposing normalized endpoints for the Binance and Kraken cryptocurrency exchange APIs. See `ARCHITECTURE.md` for the full layer breakdown and rationale, and `README.md` for endpoints and run instructions.

## Commands

Run from the repo root (`D:\RiderProjects\Exchanges`, where `Exchanges.sln` and `global.json` live):

```
dotnet restore
dotnet build                                          # whole solution
dotnet test                                            # whole solution (currently just Exchanges.Application.Tests)
dotnet run --project src/Exchanges.Presentation         # serves on http://localhost:5062
```

To run a single test: `dotnet test tests/Exchanges.Application.Tests --filter FullyQualifiedName~<TestName>`.

Swagger UI is available at `/swagger` when `ASPNETCORE_ENVIRONMENT=Development`. All endpoints require Windows/Negotiate authentication (see below), so `curl` without Windows credentials will get `401 Unauthorized` — that's expected, not a bug.

## Architecture

Four projects under `src/`, one project under `tests/`, strict one-directional dependencies:

```
Exchanges.Domain          → (nothing)
Exchanges.Application     → Domain
Exchanges.Infrastructure  → Application, Domain
Exchanges.Presentation    → Application, Infrastructure
Exchanges.Application.Tests → Application
```

- **Domain** (`src/Exchanges.Domain`) — business entities/value objects/exceptions, zero project references. Currently just `Common/BaseEntity.cs` and `Exceptions/DomainException.cs`; no business entities have been invented without a real need behind them.
- **Application** (`src/Exchanges.Application`) — use-case layer. `Abstractions/` holds interfaces Infrastructure implements (e.g. `IDateTimeProvider`); `Features/`, `DTOs/`, `Behaviors/` are scaffolded but empty until a real use case exists. `DependencyInjection.cs` exposes `AddApplication()`.
- **Infrastructure** (`src/Exchanges.Infrastructure`) — implements Application's abstractions and owns all external I/O. `ExternalServices/Binance/` and `ExternalServices/Kraken/` hold the typed `HttpClient` wrappers and each exchange's DTOs/`JsonConverter`s (order book entries arrive as raw JSON arrays like `["price","qty"]`, hence the custom converters — follow this pattern for any new order-book-style DTO). `Services/DateTimeProvider.cs` implements `IDateTimeProvider`. `DependencyInjection/InfrastructureServiceCollectionExtensions.cs` exposes `AddInfrastructure(IServiceCollection, IConfiguration)`, which registers all of the above and binds exchange base URLs from configuration (`Binance:BaseUrl`, `Kraken:BaseUrlKraken`). `Persistence/`, `Repositories/`, `Configuration/` are scaffolded and empty — no EF Core or database has been added yet.
- **Presentation** (`src/Exchanges.Presentation`) — ASP.NET Core Web API and composition root. `Program.cs` calls `AddApplication()` and `AddInfrastructure()` and stays free of business logic. `Controllers/` are thin: `HealthController` depends on the Application abstraction `IDateTimeProvider`; `BinanceController`/`KrakenController` currently call Infrastructure's exchange clients directly since there's no use case complex enough yet to justify an Application-layer indirection — when one appears, put it in `Application/Features/` and have the controller depend on that instead.

When adding a new exchange integration: add its typed `HttpClient` + DTOs under `Infrastructure/ExternalServices/{Exchange}/`, register the `HttpClient` in `InfrastructureServiceCollectionExtensions.AddInfrastructure`, add the base URL to `appsettings.json`, and add a thin controller in `Presentation/Controllers/`.

### Authentication

`Program.cs` configures Windows/Negotiate authentication with a fallback policy requiring authorization on **all** endpoints by default. New controllers are not publicly accessible unless explicitly annotated with `[AllowAnonymous]`.

### No CQRS/MediatR/Repository pattern yet

This is deliberate — these were scaffolded as empty folders (`Application/Features`, `Infrastructure/Repositories`, etc.) rather than filled with premature abstractions. Add a pattern only when a real use case needs it, not preemptively.
