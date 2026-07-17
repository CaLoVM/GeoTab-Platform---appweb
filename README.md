# GeoTab Fleet Management Platform

## Description

GeoTab is a fleet management platform that helps logistics companies monitor vehicle health, fuel
efficiency and carbon emissions. This project is a RESTful API, built with C#, .NET and ASP.NET
Core, that manages fleet monitoring operations as part of the backend modernization effort to
support real-time telemetry analytics.

The API follows a Domain-Driven Design approach, organized into two bounded contexts:

- **Fleet**: owns the `Vehicle` aggregate, its active period and computed maintenance status.
- **Telemetry**: owns the `TelemetryReport` aggregate, created through an Anti-Corruption Layer
  that validates the referenced vehicle against the Fleet bounded context before accepting a
  report.

A `ReportProcessedEvent` is published once a telemetry report is successfully persisted; the Fleet
bounded context reacts to it through an idempotent, transactional event handler that keeps the
vehicle's `LastReportId` in sync.

### Endpoints

- `POST /api/v1/telemetry-reports` — registers a new telemetry report for a vehicle.
- `GET /api/v1/vehicles` — retrieves all vehicles currently stored in the platform.

Responses are localized (English/Spanish) based on the `Accept-Language` request header, and the
database schema is populated on startup with an initial set of vehicles via EF Core's
`UseSeeding`/`UseAsyncSeeding`.

## Technology

- C# / .NET 10 / ASP.NET Core
- Entity Framework Core with MySQL
- Cortex.Mediator (CQRS command/query dispatch and domain event handling)
- Swashbuckle (OpenAPI/Swagger documentation)

## Author

Giancarlo Verastigue Martinez
