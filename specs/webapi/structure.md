# Estructura de la API de TecniGo

## Convenciones

- Los nombres de carpetas, archivos, tipos y rutas del código se mantienen en inglés para coincidir con los espacios de nombres y contratos actuales.
- La documentación del equipo está en español.
- Cada caso de uso vive en un archivo directamente dentro de `TecniGo.Api/Features/<Area>/`. Los casos implementados incluyen su ruta, validación y manejador en ese archivo.
- Las entidades y enumeraciones del dominio están en `Domain`; la persistencia y las integraciones compartidas están en `Common`.
- Los archivos marcados como `[vacío]` son marcadores de estructura y aún no implementan funcionalidad.

## Estructura actual del proyecto

```text
TecniGo.Api/
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── TecniGo.Api.csproj
├── TecniGo.Api.http
├── Properties/
│   └── launchSettings.json
├── Contracts/
│   ├── MarketplaceContracts.cs
│   └── Result.cs
├── Domain/
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── ServiceCategory.cs
│   │   ├── TechnicianProfile.cs
│   │   ├── TechnicianCategory.cs
│   │   ├── ServiceRequest.cs
│   │   ├── RequestPhoto.cs
│   │   ├── Proposal.cs
│   │   ├── ChatMessage.cs [vacío]
│   │   └── Review.cs
│   ├── Enums/
│   │   ├── UserRole.cs
│   │   ├── RequestStatus.cs
│   │   └── ProposalStatus.cs
│   └── Constants/
│       └── AppRoles.cs [vacío]
├── Common/
│   ├── Exceptions/
│   │   └── GlobalExceptionHandler.cs [vacío]
│   ├── Extensions/
│   │   ├── EndpointExtensions.cs
│   │   ├── ServiceCollectionExtensions.cs
│   │   └── ApplicationBuilderExtensions.cs
│   ├── Persistence/
│   │   ├── AppDbContext.cs
│   │   ├── CategorySeed.cs
│   │   ├── Configurations/
│   │   │   ├── UserConfiguration.cs
│   │   │   ├── ServiceCategoryConfiguration.cs
│   │   │   ├── TechnicianProfileConfiguration.cs
│   │   │   ├── TechnicianCategoryConfiguration.cs
│   │   │   ├── ServiceRequestConfiguration.cs
│   │   │   ├── RequestPhotoConfiguration.cs
│   │   │   ├── ProposalConfiguration.cs
│   │   │   ├── ChatMessageConfiguration.cs [vacío]
│   │   │   └── ReviewConfiguration.cs
│   │   └── Migrations/
│   │       ├── 202612070001_InitialMarketplace.cs
│   │       ├── 202612080001_TraducirNombresDelEsquema.cs
│   │       ├── AppDbContextModelSnapshot.cs
│   │       └── InitialMarketplace.sql
│   ├── Realtime/
│   │   ├── TrackingHub.cs
│   │   ├── ChatHub.cs [vacío]
│   │   ├── IMarketplaceNotifier.cs
│   │   └── SignalRMarketplaceNotifier.cs
│   ├── Security/
│   │   ├── JwtProvider.cs [vacío]
│   │   ├── CurrentUser.cs [vacío]
│   │   └── PasswordHasher.cs [vacío]
│   └── Storage/
│       └── FileStorageService.cs [vacío]
└── Features/
    ├── Auth/
    │   ├── Login.cs [vacío]
    │   ├── RegisterClient.cs [vacío]
    │   └── RegisterTechnician.cs [vacío]
    ├── Categories/
    │   └── GetCategories.cs [vacío]
    ├── ClientDashboard/
    │   └── GetClientDashboard.cs [vacío]
    ├── TechnicianDashboard/
    │   ├── GetTechnicianDashboard.cs [vacío]
    │   └── ToggleAvailability.cs [vacío]
    ├── Requests/
    │   ├── CreateRequest.cs
    │   ├── GetNearbyRequests.cs
    │   ├── GetRequestDetail.cs [vacío]
    │   └── GetMyRequests.cs [vacío]
    ├── Proposals/
    │   ├── SubmitProposal.cs
    │   └── AcceptProposal.cs
    ├── Tracking/
    │   ├── UpdateLocation.cs [vacío]
    │   └── UpdateServiceStatus.cs [vacío]
    ├── Chat/
    │   ├── GetMessages.cs [vacío]
    │   └── SendMessage.cs [vacío]
    ├── Technicians/
    │   └── GetTechnicianProfile.cs [vacío]
    └── Reviews/
        └── CreateReview.cs [vacío]
```

Los detalles de la arquitectura están en [architecture.md](../architecture.md). Los casos de uso implementados y sus criterios están en [mvp-foundation.md](./features/mvp-foundation.md).

## Módulos pendientes de implementación

Los archivos marcados como vacíos son únicamente marcadores para organizar el trabajo: no contienen contratos, reglas ni comportamiento aprobado. Antes de implementarlos se definirán sus especificaciones y criterios de aceptación.

## Estado

- Las enumeraciones de usuario, solicitud y propuesta están separadas en archivos individuales.
- Las funcionalidades de solicitudes y propuestas implementadas están directamente en sus carpetas de área, sin subcarpetas por operación.
- Los nombres físicos de tablas y columnas de PostgreSQL están en español; los nombres de C# y los contratos HTTP permanecen en inglés.
- La lista excluye los directorios generados `bin/` y `obj/`.
