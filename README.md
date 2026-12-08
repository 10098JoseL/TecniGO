# TecniGo

Marketplace para conectar a personas que necesitan servicios técnicos para el hogar con técnicos que pueden atenderlos.

> **Estado:** desarrollo activo. El alcance implementado actualmente cubre la creación de solicitudes, la búsqueda de solicitudes cercanas, el envío y la aceptación de propuestas, además de la pantalla de bienvenida móvil.

## Contenido

- [Descripción](#descripción)
- [Estado del proyecto](#estado-del-proyecto)
- [Tecnologías](#tecnologías)
- [Estructura del repositorio](#estructura-del-repositorio)
- [Requisitos](#requisitos)
- [Puesta en marcha local](#puesta-en-marcha-local)
- [API disponible](#api-disponible)
- [Especificaciones y contribución](#especificaciones-y-contribución)
- [Seguridad](#seguridad)

## Descripción

TecniGo permite que los clientes publiquen necesidades de servicio, que los técnicos encuentren solicitudes cercanas y envíen propuestas, y que los clientes acepten una propuesta.

La solución está dividida en una API ASP.NET Core, una aplicación móvil .NET MAUI y una base de datos PostgreSQL con PostGIS. El frontend consume la API mediante HTTP y no referencia el proyecto backend.

## Estado del proyecto

### Implementado

- API para crear solicitudes de servicio y consultar solicitudes cercanas.
- API para enviar propuestas y aceptar una propuesta de forma atómica.
- Persistencia con EF Core y PostgreSQL/PostGIS; consultas de cercanía con Dapper.
- Notificaciones relacionadas con propuestas mediante SignalR.
- Pantalla móvil de bienvenida.

### En desarrollo o pendiente

- La mayoría de las carpetas y archivos de funcionalidades móviles y de API son marcadores estructurales.
- Autenticación, autorización, chat, pagos, carga de archivos y demás funcionalidades requieren especificación e implementación antes de considerarse disponibles.
- La API todavía recibe identificadores de actor en algunas solicitudes; esto no constituye autorización apta para producción.

## Tecnologías

| Componente | Tecnología |
| --- | --- |
| Backend | ASP.NET Core Minimal API, .NET 11 |
| Persistencia | Entity Framework Core, Dapper, PostgreSQL y PostGIS |
| Tiempo real | SignalR |
| Aplicación móvil | .NET MAUI con MVVM |
| Especificación | Desarrollo guiado por especificaciones en `specs/` |

## Estructura del repositorio

```text
TecniGo.Api/       API y casos de uso del backend
TecniGo.Fronted/   Aplicación móvil .NET MAUI
database/          Inicialización SQL para una base nueva
specs/             Especificaciones de producto y arquitectura
```

- [Estructura del frontend](specs/frontend/structure.md)
- [Estructura de la Web API](specs/webapi/structure.md)
- [Esquema de base de datos](specs/database/schema.md)
- [Índice de especificaciones](specs/README.md)

## Requisitos

- .NET SDK `11.0.100` o una versión compatible con la política de [`global.json`](global.json).
- PostgreSQL con la extensión PostGIS.
- Para ejecutar la aplicación móvil: workload de .NET MAUI y un emulador o dispositivo compatible con el destino elegido.
- Para aplicar migraciones: herramientas locales de EF Core incluidas en el manifiesto `.config/dotnet-tools.json`.

## Puesta en marcha local

Ejecuta los comandos desde la raíz del repositorio.

### 1. Restaurar dependencias

```powershell
dotnet restore TecniGo.Api\TecniGo.Api.csproj
dotnet tool restore
```

### 2. Crear la base de datos

Crea una base vacía llamada `tecnigo` en PostgreSQL (omite el comando si ya existe):

```powershell
psql -U postgres -d postgres -c "CREATE DATABASE tecnigo;"
```

Configura la cadena de conexión en la misma terminal:

```powershell
$env:ConnectionStrings__TecniGo = "Host=localhost;Port=5432;Database=tecnigo;Username=postgres;Password=CAMBIAR_ESTE_VALOR"
```

No guardes contraseñas reales en el repositorio.

Para crear el esquema, elige una de estas opciones:

**Opción recomendada: aplicar las migraciones de EF Core**

```powershell
dotnet ef database update --project TecniGo.Api
```

**Alternativa para una base nueva: ejecutar el script de inicialización**

```powershell
psql -U postgres -d tecnigo -f database\init.sql
```

`database/init.sql` está destinado a inicializar una base nueva. Para actualizar una base existente, utiliza las migraciones de EF Core.

### 3. Ejecutar la API

Mantén configurada la cadena de conexión en la terminal y ejecuta:

```powershell
dotnet run --project TecniGo.Api
```

La API publica `GET /health`. En el entorno Development, OpenAPI está disponible en `/openapi/v1.json`. La URL y el puerto locales se muestran al iniciar la aplicación.

### 4. Compilar y ejecutar la aplicación móvil

Con los workloads MAUI requeridos instalados, puedes compilar el destino Android:

```powershell
dotnet build TecniGo.Fronted\TecniGo.Fronted.csproj -f net11.0-android
```

Para desplegarla, abre la solución en VS Code, selecciona un destino mediante las herramientas de .NET MAUI y ejecuta la sesión de depuración.

## API disponible

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/health` | Comprueba que la API está activa. |
| `POST` | `/api/requests` | Crea una solicitud de servicio. |
| `GET` | `/api/technicians/requests/nearby` | Busca solicitudes cercanas. |
| `POST` | `/api/requests/{requestId}/proposals` | Envía una propuesta para una solicitud. |
| `POST` | `/api/requests/{requestId}/proposals/{proposalId}/accept` | Acepta una propuesta. |

El hub de SignalR está disponible en `/hubs/tracking`. Los detalles de contratos y criterios de aceptación están en la [especificación del marketplace](specs/webapi/features/mvp-foundation.md).

## Especificaciones y contribución

Las especificaciones en `specs/` son la fuente de verdad del comportamiento y la arquitectura. Antes de cambiar comportamiento:

1. Revisa las especificaciones existentes y sus preguntas abiertas.
2. Actualiza o añade los escenarios de aceptación y contratos pertinentes.
3. Implementa el cambio siguiendo las convenciones de [AGENTS.md](AGENTS.md).
4. Verifica los escenarios afectados y registra el estado en la especificación correspondiente.

## Seguridad

La implementación actual está en desarrollo y **no debe exponerse como un servicio de producción sin completar la autenticación y autorización**. Los identificadores de actor enviados en algunas solicitudes no prueban la identidad del usuario. No incluyas secretos ni cadenas de conexión reales en el código o en los commits.
