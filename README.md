# Exchanges

An ASP.NET Core 8 Web API built on Clean Architecture, currently exposing normalized endpoints for the Binance and Kraken cryptocurrency exchange APIs.

See [ARCHITECTURE.md](ARCHITECTURE.md) for how the layers are structured and why.

## Solution structure

```text
Exchanges.sln
src/
├── Exchanges.Domain/          Business entities, value objects, domain exceptions. No dependencies.
├── Exchanges.Application/     Use-case abstractions (interfaces Infrastructure implements).
├── Exchanges.Infrastructure/  HTTP clients for Binance/Kraken, DI registration, external DTOs.
└── Exchanges.Presentation/    ASP.NET Core Web API — controllers and composition root (Program.cs).
tests/
└── Exchanges.Application.Tests/  xUnit tests for the Application layer.
```

| Project | Responsibility |
|---|---|
| `Exchanges.Domain` | Core business concepts. No framework or infrastructure dependencies. |
| `Exchanges.Application` | Use cases and the abstractions Infrastructure must implement. Depends on Domain only. |
| `Exchanges.Infrastructure` | Concrete implementations: exchange API clients, external-API DTOs, DI wiring. Depends on Application and Domain. |
| `Exchanges.Presentation` | Web API host and composition root. Depends on Application and Infrastructure. |
| `Exchanges.Application.Tests` | Tests for the Application layer. |

## Running the project

Requires the .NET 8 SDK (pinned via `global.json`).

```bash
dotnet restore
dotnet build
dotnet run --project src/Exchanges.Presentation
```

The API listens on `http://localhost:5062` (and `https://localhost:7081` under the `https` launch profile). In the `Development` environment, Swagger UI is available at `/swagger`.

All endpoints require Windows/Negotiate authentication (configured in `Program.cs` via a default `FallbackPolicy`), so requests without valid Windows credentials receive `401 Unauthorized`.

`src/Exchanges.Presentation/Exchanges.Presentation.http` contains sample requests (JetBrains Rider / VS Code REST Client format) that can be run against a running instance.

## Running tests

```bash
dotnet test
```

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/health` | Returns `{ "status": "ok", "timestampUtc": "..." }` — confirms the app is running and the Application/Infrastructure layers are wired correctly. |
| GET | `/api/Binance/exchange-info` | Binance exchange info (symbols, status). |
| GET | `/api/Binance/BinanceOrderBook?symbol={symbol}` | Binance order book for a symbol (e.g. `BTCUSDT`). |
| GET | `/api/kraken/OrderBook` | Kraken order book for the `XXBTZUSD` pair. |
