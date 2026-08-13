# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

An ASP.NET Core 8 Web API that aggregates market data from cryptocurrency exchanges. It currently talks to Binance and Kraken, exposing normalized endpoints for exchange info and order books.

## Commands

The solution file (`Exchanges.sln`) lives one directory above the project file (`Exchanges.csproj`). Run commands from whichever directory is convenient — both work:

```
dotnet build ../Exchanges.sln      # or: dotnet build Exchanges.csproj
dotnet run                         # from this project directory; serves on http://localhost:5062
```

There are no automated tests in this repo yet. `Exchanges.http` contains a sample manual request (JetBrains Rider / VS Code REST Client format) that can be run against a running instance.

When running in the `Development` environment, Swagger UI is available at `/swagger` (this is also the default launch URL in `Properties/launchSettings.json`).

## Architecture

Requests flow: **Controller → typed HttpClient → exchange REST API**, with per-exchange DTOs and JSON converters handling the deserialization quirks of each exchange's wire format.

- `Endpoints/Controllers/{Exchange}/` — thin `ApiController`s (e.g. `BinanceController`, `KrakenController`) that just call a client and wrap the result in `Ok(...)`. Routes are `api/Binance/...` and `api/kraken/...`.
- `Data/Clients/{Exchange}/` — one class per exchange concern, each wrapping a typed `HttpClient` registered in `Program.cs` (e.g. `BinanceClient` for exchange info, `BinanceOrderBookClient` for order books, `KrakenClient` for order books). Each client calls a single REST endpoint, reads the raw JSON string, and deserializes it with `System.Text.Json`.
- `Models/DTOs/{Exchange}/` — response DTOs plus a custom `JsonConverter<T>` per exchange (`BinanceConverter`, `KrakenConverter`) for order book entries. Both Binance and Kraken represent an order book level as a raw JSON array (e.g. `["price", "qty", timestamp]`) rather than an object, so the converters manually read array elements and parse decimals from strings — this pattern must be followed for any new order-book-style DTO.
- `DependencyInjection.cs` and `Services/NewService.cs` are currently empty placeholder files — service registration for exchange clients currently happens directly in `Program.cs` via `AddHttpClient<T>`, not through `DependencyInjection.cs`.
- `Data/Repositories/` is an empty folder scaffolded in the `.csproj` but not yet used.

### Configuration

Each exchange's base URL is read from `appsettings.json` (`Binance:BaseUrl`, `Kraken:BaseUrlKraken`) and bound to its typed `HttpClient`'s `BaseAddress` in `Program.cs`. When adding a new exchange client, register it the same way: add the base URL to `appsettings.json`, then `builder.Services.AddHttpClient<TClient>(client => client.BaseAddress = new Uri(builder.Configuration["Exchange:Key"]!))`.

### Authentication

`Program.cs` configures Windows/Negotiate authentication (`AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate()`) with a fallback policy that requires authorization on **all** endpoints by default. Keep this in mind when adding controllers — they are not publicly accessible unless explicitly annotated with `[AllowAnonymous]`.

### JSON deserialization quirks

Binance client deserializes with `PropertyNameCaseInsensitive = true`; the Kraken client explicitly uses `PropertyNameCaseInsensitive = false` — Kraken's JSON keys are case-sensitive pair/asset codes (e.g. `XXBTZUSD`), so don't change this without checking real API responses.
