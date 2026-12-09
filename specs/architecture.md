# Arquitectura de la aplicación TecniGO

## Estado
Aprobada para su adopción incremental.

## Objetivos
- Mantener la API ASP.NET Core como Minimal API organizada por casos de uso y cortes verticales.
- Mantener el cliente .NET MAUI separado de los ensamblados del backend y organizar sus pantallas por funcionalidad con MVVM.
- Hacer explícita la composición al iniciar la aplicación y mantener el registro de funcionalidades y sus rutas cerca de su implementación.
- Preferir un monolito modular y agregar abstracciones solo para comportamientos compartidos o infraestructura reemplazable.

## Convenciones del backend
- `Features/<Area>/<UseCase>.cs` contiene la ruta Minimal API, la validación, el manejador y la lógica del caso de uso en un solo archivo.
- Cada funcionalidad expone métodos de extensión pequeños para registrar servicios y mapear rutas.
- `Program.cs` es el punto de composición; `Common/Extensions` contiene la composición global de servicios, canalizaciones y rutas.
- `Domain/Entities` y `Domain/Enums` contienen los tipos del dominio. El mapeo de EF Core pertenece a `Common/Persistence/Configurations`; las migraciones y `AppDbContext` están en `Common/Persistence`.
- Los nombres físicos de tablas y columnas de PostgreSQL están en español; los nombres de entidades y propiedades de C# y los contratos HTTP permanecen en inglés y se mapean mediante las configuraciones de EF Core.
- `Common/Realtime`, `Common/Security` y `Common/Storage` contienen integraciones para esas responsabilidades. No se crean archivos marcadores para funcionalidades no implementadas, salvo que se soliciten explícitamente como andamiaje; esos marcadores deben documentarse como no implementados y no aparentar funcionalidad terminada.
- `Contracts/` contiene los contratos HTTP de intercambio. Las rutas nunca devuelven directamente entidades de persistencia.
- Esta arquitectura no requiere controladores MVC, una capa genérica de repositorios, un mediador ni un bus de servicios distribuido.

## Convenciones del frontend
- `Features/<Feature>/Views/` contiene páginas MAUI y componentes de vista propios de cada funcionalidad.
- `Features/<Feature>/ViewModels/` contiene el estado enlazable y los comandos. Las vistas se encargan únicamente de la presentación específica de la plataforma.
- `Features/<Feature>/Models/` contiene modelos de datos y DTO de API específicos de cada funcionalidad.
- `Core/` contiene constantes globales, navegación, modelos de vista base, helpers, elementos de presentación y manejo de errores compartidos cuando varias funcionalidades los necesiten.
- `Shared/` contiene componentes de interfaz reutilizables, convertidores y diccionarios de recursos.
- `Services/` contiene integraciones compartidas de API, autenticación, tiempo real, ubicación, medios, conectividad y adaptadores de plataforma.
- Las páginas y los modelos de vista se registran mediante la inyección de dependencias de MAUI. El frontend consume contratos HTTP y nunca referencia `TecniGo.Api`.

## Escenarios de aceptación
1. Dado un nuevo caso de uso del backend, al agregarlo, su mapeo Minimal API, manejo de solicitudes y validación quedan dentro de su corte funcional; solo la configuración compartida o global queda fuera.
2. Dada una nueva pantalla móvil, al agregarla, su vista y modelo de vista quedan en la misma funcionalidad, y el modelo de vista se resuelve mediante inyección de dependencias.
3. Al iniciar cualquiera de las aplicaciones, la configuración global permanece en el punto de composición y el comportamiento específico de cada funcionalidad permanece junto a su registro.
4. Cuando MAUI consume una función del backend, se comunica mediante HTTP y no referencia tipos del proyecto `TecniGo.Api`.

## Estado de implementación
- API: se mantienen los cortes Minimal API alineados con la estructura objetivo; las entidades y enumeraciones actuales están en `Domain`, la persistencia, configuraciones, migraciones y tiempo real están en `Common`, y la composición del host está en `Common/Extensions`.
- Se están implementando los contratos de autenticación, seguridad, chat, almacenamiento privado, paneles, seguimiento y reseñas definidos en [la especificación del Web API completo](webapi/features/complete-marketplace-api.md).
- Frontend: la pantalla de bienvenida se trasladó a una funcionalidad con modelo de vista e inyección de dependencias; se añadió el andamiaje de carpetas y archivos solicitado para las demás funcionalidades, pero esos marcadores no implementan pantallas ni servicios.
- Verificación: la compilación de la API pasó tras la migración estructural. La compilación MAUI para Android pasó en la actualización anterior del frontend. Se intentó compilar toda la solución; los destinos iOS y Windows están bloqueados por archivos faltantes en la caché local de paquetes NuGet.
