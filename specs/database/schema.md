# Especificación de la base de datos

## Estado

Los nombres físicos en español están mapeados en EF Core y en el script de inicialización. La migración para renombrar un esquema anterior está creada; su ejecución contra una base activa y la verificación de PostgreSQL siguen pendientes.

## Convenciones

- PostgreSQL/PostGIS es la fuente autoritativa de los datos persistidos.
- Los nombres físicos de las tablas y columnas están en español y usan caracteres ASCII, sin tildes ni `ñ`.
- Los nombres de las entidades y propiedades C# y los contratos JSON HTTP se mantienen en inglés; las configuraciones de EF Core realizan el mapeo.
- Las propiedades de navegación de EF Core no se almacenan como columnas.
- Los valores persistidos de los enums, como `Requested`, `Accepted` y `Pending`, permanecen en inglés para conservar el comportamiento actual.

## Mapeo de entidades y tablas

| Entidad C# | Tabla PostgreSQL | Columnas |
| --- | --- | --- |
| `User` | `Usuarios` | `Id`, `NombreCompleto`, `Correo`, `HashContrasena`, `Telefono`, `Rol`, `UrlAvatar`, `FechaCreacion` |
| `ServiceCategory` | `CategoriasServicio` | `Id`, `Nombre`, `NombreIcono`, `IdentificadorUrl` |
| `TechnicianProfile` | `PerfilesTecnicos` | `UsuarioId`, `Biografia`, `AniosExperiencia`, `EstaDisponible`, `RadioCoberturaKm`, `UbicacionActual`, `FechaActualizacionUbicacion`, `CalificacionPromedio`, `TrabajosCompletados` |
| `TechnicianCategory` | `CategoriasTecnicos` | `TecnicoId`, `CategoriaId` |
| `ServiceRequest` | `SolicitudesServicio` | `Id`, `ClienteId`, `CategoriaId`, `Titulo`, `Descripcion`, `Direccion`, `Ubicacion`, `FechaProgramada`, `PresupuestoEstimado`, `Estado`, `TecnicoAsignadoId`, `FechaCreacion` |
| `RequestPhoto` | `FotosSolicitud` | `Id`, `SolicitudId`, `UrlImagen` |
| `Proposal` | `Propuestas` | `Id`, `SolicitudId`, `TecnicoId`, `PrecioOfertado`, `Mensaje`, `MinutosLlegadaEstimados`, `Estado`, `FechaCreacion` |
| `Review` | `Resenas` | `Id`, `SolicitudId`, `ClienteId`, `TecnicoId`, `Calificacion`, `Puntualidad`, `Calidad`, `Comentario`, `FechaCreacion` |
| `ChatMessage` | `MensajesChat` | `Id`, `SolicitudId`, `RemitenteId`, `Texto`, `FechaCreacion` |

## Reglas de persistencia

- Las ubicaciones se almacenan como `geography(Point,4326)`; al construir un punto se usa X=longitud y Y=latitud.
- Los importes se almacenan como `numeric(12,2)`.
- Las categorías iniciales se insertan en `CategoriasServicio`.
- Las contraseñas se almacenan únicamente como hash PBKDF2; nunca se persiste el texto original.
- Las claves, restricciones, índices y relaciones deben conservar las invariantes del marketplace descritas en la [especificación del MVP](../webapi/features/mvp-foundation.md).

## Inicialización y migraciones

- `database/init.sql` crea el esquema en español para una base nueva.
- `InitialMarketplace.sql` conserva el esquema histórico utilizado por la migración inicial.
- `202612080001_TraducirNombresDelEsquema` renombra tablas y columnas existentes sin recrear sus datos.
- Para actualizar una base existente se usan migraciones de EF Core; `database/init.sql` es solo para inicializar una base nueva.

## Criterios de aceptación

1. Una base nueva inicializada mediante migraciones o el script de inicio termina con las tablas y columnas indicadas en este documento.
2. Al aplicar la migración de renombrado sobre el esquema anterior, los datos y relaciones se conservan y los identificadores físicos quedan en español.
3. Las consultas de EF Core y Dapper siguen usando el mapeo y devuelven los contratos HTTP existentes sin cambios.

## Trazabilidad

| Elemento | Implementación |
| --- | --- |
| Mapeo entidad-columna | `TecniGo.Api/Common/Persistence/Configurations/` |
| Migración de renombrado | `TecniGo.Api/Common/Persistence/Migrations/202612080001_TraducirNombresDelEsquema.cs` |
| Inicialización de base nueva | `database/init.sql` |
| Consulta geoespacial | `TecniGo.Api/Features/Requests/GetNearbyRequests.cs` |
