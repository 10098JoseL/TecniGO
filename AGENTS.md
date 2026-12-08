# TecniGo repository guidance

## Specification-driven development
- Treat `specs/` as the source of truth for product behavior and architecture.
- Before changing behavior, update or add the relevant spec, acceptance scenarios, and data/API contracts.
- Keep implementation changes traceable to a spec. If code and spec disagree, resolve the discrepancy explicitly.
- Do not implement behavior that is still marked open or ambiguous in a spec.
- Keep specs technology-aware only where needed; describe user outcomes and invariants first.

## Engineering conventions
- Backend targets .NET 11 and uses Minimal API vertical slices in `TecniGo.Api/Features`; each use case owns its route, validation, and handler.
- Backend domain entities and business enums live in `TecniGo.Api/Domain`; EF Core context, entity configurations, migrations, realtime integrations, and host extensions live under `TecniGo.Api/Common`.
- API wire contracts live in `TecniGo.Api/Contracts`; mobile code consumes the HTTP API and must not reference the backend project.
- MAUI screens are organized by feature under `TecniGo.Fronted/Features` using MVVM; views and view models are resolved through dependency injection.
- Persist geospatial coordinates as PostGIS `geography(Point,4326)` and validate longitude/latitude order.
- Validate requests at the boundary and enforce business invariants again in persistence/transactions.
- Keep database schema changes in EF Core migrations and maintain the SQL bootstrap/seed script with them.
- Do not log secrets, authentication tokens, or private message content.

## Delivery
- Update the relevant spec and this guidance when conventions change.
- Record implementation status in the feature spec. Tests must be derived from acceptance scenarios.
