-- Fresh-database bootstrap for local PostgreSQL. Use EF migrations to upgrade an existing database.
CREATE EXTENSION IF NOT EXISTS postgis;

CREATE TABLE IF NOT EXISTS "Usuarios" (
    "Id" uuid PRIMARY KEY,
    "NombreCompleto" varchar(160) NOT NULL,
    "Correo" varchar(320) NOT NULL UNIQUE,
    "HashContrasena" varchar(256) NOT NULL,
    "Telefono" varchar(32),
    "Rol" varchar(24) NOT NULL,
    "UrlAvatar" varchar(2048),
    "FechaCreacion" timestamptz NOT NULL DEFAULT now()
);
CREATE TABLE IF NOT EXISTS "CategoriasServicio" (
    "Id" uuid PRIMARY KEY,
    "Nombre" varchar(120) NOT NULL,
    "NombreIcono" varchar(80) NOT NULL,
    "IdentificadorUrl" varchar(120) NOT NULL UNIQUE
);
CREATE TABLE IF NOT EXISTS "PerfilesTecnicos" (
    "UsuarioId" uuid PRIMARY KEY REFERENCES "Usuarios"("Id") ON DELETE CASCADE,
    "Biografia" varchar(2000) NOT NULL,
    "AniosExperiencia" integer NOT NULL CHECK ("AniosExperiencia" >= 0),
    "EstaDisponible" boolean NOT NULL,
    "RadioCoberturaKm" numeric(7,2) NOT NULL CHECK ("RadioCoberturaKm" > 0 AND "RadioCoberturaKm" <= 500),
    "UbicacionActual" geography(Point,4326),
    "FechaActualizacionUbicacion" timestamptz,
    "CalificacionPromedio" numeric(3,2) NOT NULL CHECK ("CalificacionPromedio" BETWEEN 0 AND 5),
    "TrabajosCompletados" integer NOT NULL
);
CREATE INDEX IF NOT EXISTS "IX_PerfilesTecnicos_UbicacionActual" ON "PerfilesTecnicos" USING gist ("UbicacionActual");
CREATE TABLE IF NOT EXISTS "CategoriasTecnicos" (
    "TecnicoId" uuid NOT NULL REFERENCES "PerfilesTecnicos"("UsuarioId") ON DELETE CASCADE,
    "CategoriaId" uuid NOT NULL REFERENCES "CategoriasServicio"("Id") ON DELETE RESTRICT,
    PRIMARY KEY ("TecnicoId", "CategoriaId")
);
CREATE TABLE IF NOT EXISTS "SolicitudesServicio" (
    "Id" uuid PRIMARY KEY,
    "ClienteId" uuid NOT NULL REFERENCES "Usuarios"("Id") ON DELETE RESTRICT,
    "CategoriaId" uuid NOT NULL REFERENCES "CategoriasServicio"("Id") ON DELETE RESTRICT,
    "Titulo" varchar(120) NOT NULL,
    "Descripcion" varchar(4000) NOT NULL,
    "Direccion" varchar(300) NOT NULL,
    "Ubicacion" geography(Point,4326) NOT NULL,
    "FechaProgramada" timestamptz,
    "PresupuestoEstimado" numeric(12,2) CHECK ("PresupuestoEstimado" IS NULL OR "PresupuestoEstimado" > 0),
    "Estado" varchar(24) NOT NULL,
    "TecnicoAsignadoId" uuid REFERENCES "PerfilesTecnicos"("UsuarioId") ON DELETE RESTRICT,
    "FechaCreacion" timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX IF NOT EXISTS "IX_SolicitudesServicio_Ubicacion" ON "SolicitudesServicio" USING gist ("Ubicacion");
CREATE INDEX IF NOT EXISTS "IX_SolicitudesServicio_Estado_FechaCreacion" ON "SolicitudesServicio" ("Estado", "FechaCreacion");
CREATE TABLE IF NOT EXISTS "FotosSolicitud" (
    "Id" uuid PRIMARY KEY,
    "SolicitudId" uuid NOT NULL REFERENCES "SolicitudesServicio"("Id") ON DELETE CASCADE,
    "UrlImagen" varchar(2048) NOT NULL
);
CREATE TABLE IF NOT EXISTS "Propuestas" (
    "Id" uuid PRIMARY KEY,
    "SolicitudId" uuid NOT NULL REFERENCES "SolicitudesServicio"("Id") ON DELETE CASCADE,
    "TecnicoId" uuid NOT NULL REFERENCES "PerfilesTecnicos"("UsuarioId") ON DELETE RESTRICT,
    "PrecioOfertado" numeric(12,2) NOT NULL CHECK ("PrecioOfertado" > 0),
    "Mensaje" varchar(1000) NOT NULL,
    "MinutosLlegadaEstimados" integer NOT NULL CHECK ("MinutosLlegadaEstimados" BETWEEN 1 AND 10080),
    "Estado" varchar(24) NOT NULL,
    "FechaCreacion" timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT "AK_Propuestas_SolicitudId_TecnicoId" UNIQUE ("SolicitudId", "TecnicoId")
);
CREATE INDEX IF NOT EXISTS "IX_Propuestas_SolicitudId_Estado" ON "Propuestas" ("SolicitudId", "Estado");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Propuestas_UnaAceptadaPorSolicitud" ON "Propuestas" ("SolicitudId") WHERE "Estado" = 'Accepted';
CREATE TABLE IF NOT EXISTS "Resenas" (
    "Id" uuid PRIMARY KEY,
    "SolicitudId" uuid NOT NULL UNIQUE REFERENCES "SolicitudesServicio"("Id") ON DELETE CASCADE,
    "ClienteId" uuid NOT NULL REFERENCES "Usuarios"("Id") ON DELETE RESTRICT,
    "TecnicoId" uuid NOT NULL REFERENCES "PerfilesTecnicos"("UsuarioId") ON DELETE RESTRICT,
    "Calificacion" smallint NOT NULL CHECK ("Calificacion" BETWEEN 1 AND 5),
    "Puntualidad" smallint NOT NULL CHECK ("Puntualidad" BETWEEN 1 AND 5),
    "Calidad" smallint NOT NULL CHECK ("Calidad" BETWEEN 1 AND 5),
    "Comentario" varchar(2000),
    "FechaCreacion" timestamptz NOT NULL DEFAULT now()
);
CREATE TABLE IF NOT EXISTS "MensajesChat" (
    "Id" uuid PRIMARY KEY,
    "SolicitudId" uuid NOT NULL REFERENCES "SolicitudesServicio"("Id") ON DELETE CASCADE,
    "RemitenteId" uuid NOT NULL REFERENCES "Usuarios"("Id") ON DELETE RESTRICT,
    "Texto" varchar(2000) NOT NULL,
    "FechaCreacion" timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX IF NOT EXISTS "IX_MensajesChat_SolicitudId_FechaCreacion"
    ON "MensajesChat" ("SolicitudId", "FechaCreacion");
CREATE INDEX IF NOT EXISTS "IX_MensajesChat_RemitenteId" ON "MensajesChat" ("RemitenteId");

INSERT INTO "CategoriasServicio" ("Id", "Nombre", "NombreIcono", "IdentificadorUrl") VALUES
('00000000-0000-0000-0000-000000000001','Electricidad domiciliaria','bolt','electricidad-domiciliaria'),
('00000000-0000-0000-0000-000000000002','Mantenimiento de PC','computer','mantenimiento-de-pc'),
('00000000-0000-0000-0000-000000000003','Formateo e instalación de Windows','windows','formateo-instalacion-windows'),
('00000000-0000-0000-0000-000000000004','Instalación de software','software','instalacion-de-software'),
('00000000-0000-0000-0000-000000000005','Reparación de laptops','laptop','reparacion-de-laptops'),
('00000000-0000-0000-0000-000000000006','Instalación de impresoras','printer','instalacion-de-impresoras'),
('00000000-0000-0000-0000-000000000007','Redes y WiFi','wifi','redes-y-wifi'),
('00000000-0000-0000-0000-000000000008','Configuración de routers','router','configuracion-de-routers'),
('00000000-0000-0000-0000-000000000009','Mantenimiento electrónico','circuit','mantenimiento-electronico'),
('00000000-0000-0000-0000-000000000010','Cámaras de seguridad','camera','camaras-de-seguridad'),
('00000000-0000-0000-0000-000000000011','Soporte técnico general','support','soporte-tecnico-general'),
('00000000-0000-0000-0000-000000000012','Otros','tools','otros')
ON CONFLICT ("Id") DO NOTHING;
