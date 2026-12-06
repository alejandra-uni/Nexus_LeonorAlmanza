/* NEXUS - Base de datos inicial
   Ejecutar completo en SQL Server Management Studio (SSMS).
*/
IF DB_ID(N'NexusDB') IS NULL
    CREATE DATABASE NexusDB;
GO
USE NexusDB;
GO

IF OBJECT_ID('dbo.Realidad','U') IS NULL
CREATE TABLE dbo.Realidad(
    RealidadId INT IDENTITY(1,1) PRIMARY KEY,
    Codigo NVARCHAR(20) NOT NULL UNIQUE,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(300) NOT NULL,
    Disponible BIT NOT NULL DEFAULT 1
);

IF OBJECT_ID('dbo.Cadete','U') IS NULL
CREATE TABLE dbo.Cadete(
    CadeteId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Edad INT NOT NULL CHECK(Edad BETWEEN 1 AND 99),
    Energia INT NOT NULL CHECK(Energia BETWEEN 0 AND 100),
    Estabilidad INT NOT NULL CHECK(Estabilidad BETWEEN 0 AND 100),
    RealidadActualId INT NULL REFERENCES dbo.Realidad(RealidadId),
    FechaRegistro DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);

IF OBJECT_ID('dbo.Partida','U') IS NULL
CREATE TABLE dbo.Partida(
    PartidaId INT IDENTITY(1,1) PRIMARY KEY,
    CadeteId INT NOT NULL REFERENCES dbo.Cadete(CadeteId),
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    FechaActualizacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    Estado NVARCHAR(20) NOT NULL DEFAULT 'activa'
        CHECK(Estado IN ('activa','pausada','finalizada')),
    RealidadActualId INT NOT NULL REFERENCES dbo.Realidad(RealidadId),
    FilaJugador INT NOT NULL DEFAULT 0,
    ColumnaJugador INT NOT NULL DEFAULT 0
);

IF OBJECT_ID('dbo.Mision','U') IS NULL
CREATE TABLE dbo.Mision(
    MisionId INT IDENTITY(1,1) PRIMARY KEY,
    RealidadId INT NOT NULL REFERENCES dbo.Realidad(RealidadId),
    Titulo NVARCHAR(120) NOT NULL,
    Descripcion NVARCHAR(300) NOT NULL,
    TipoObjetivo NVARCHAR(50) NOT NULL,
    CantidadObjetivo INT NOT NULL DEFAULT 3,
    Recompensa NVARCHAR(150) NULL
);

IF OBJECT_ID('dbo.ProgresoMision','U') IS NULL
CREATE TABLE dbo.ProgresoMision(
    ProgresoMisionId INT IDENTITY(1,1) PRIMARY KEY,
    PartidaId INT NOT NULL REFERENCES dbo.Partida(PartidaId),
    MisionId INT NOT NULL REFERENCES dbo.Mision(MisionId),
    CantidadActual INT NOT NULL DEFAULT 0 CHECK(CantidadActual>=0),
    Estado NVARCHAR(20) NOT NULL DEFAULT 'disponible',
    FechaCompletada DATETIME2 NULL,
    CONSTRAINT UQ_Progreso_Partida_Mision UNIQUE(PartidaId,MisionId)
);

IF OBJECT_ID('dbo.Recurso','U') IS NULL
CREATE TABLE dbo.Recurso(
    RecursoId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NULL,
    Tipo NVARCHAR(50) NOT NULL
);

IF OBJECT_ID('dbo.Inventario','U') IS NULL
CREATE TABLE dbo.Inventario(
    InventarioId INT IDENTITY(1,1) PRIMARY KEY,
    PartidaId INT NOT NULL REFERENCES dbo.Partida(PartidaId),
    RecursoId INT NOT NULL REFERENCES dbo.Recurso(RecursoId),
    Cantidad INT NOT NULL DEFAULT 0 CHECK(Cantidad>=0),
    CONSTRAINT UQ_Inventario_Partida_Recurso UNIQUE(PartidaId,RecursoId)
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Realidad)
INSERT INTO dbo.Realidad(Codigo,Nombre,Descripcion) VALUES
('IRIS-07','Valle de Cristal','Formaciones luminosas y cristales de energía.'),
('IRIS-12','Sector Abisal','Zona profunda con señales desconocidas.'),
('IRIS-21','Zona de Interferencia','Realidad afectada por interferencias.');

IF NOT EXISTS (SELECT 1 FROM dbo.Mision)
INSERT INTO dbo.Mision(RealidadId,Titulo,Descripcion,TipoObjetivo,CantidadObjetivo)
SELECT RealidadId,'Recolectar cristales','Reúne tres recursos para completar la exploración.','recoleccion',3
FROM dbo.Realidad;

IF NOT EXISTS (SELECT 1 FROM dbo.Recurso)
INSERT INTO dbo.Recurso(Nombre,Descripcion,Tipo) VALUES
('Cristal de energía','Fragmento energético recuperable en exploración.','energia'),
('Señal IRIS','Registro de señal detectada.','datos'),
('Fragmento dimensional','Material de una realidad alterna.','dimensional');
GO

SELECT 'NEXUS DATABASE CREADA CORRECTAMENTE' AS Resultado;
SELECT * FROM dbo.Realidad;

IF COL_LENGTH('dbo.Partida','EstadoRC') IS NULL ALTER TABLE dbo.Partida ADD EstadoRC NVARCHAR(MAX) NULL;
GO

INSERT dbo.Realidad(Codigo,Nombre,Descripcion) SELECT v.Codigo,v.Nombre,v.Descripcion FROM (VALUES ('IRIS-30','Laberinto de Neón','Corredores de memoria'),('IRIS-31','Santuario perdido','Recuerdos de Aurora'),('IRIS-32','Núcleo de IRIS','La última realidad')) v(Codigo,Nombre,Descripcion) WHERE NOT EXISTS(SELECT 1 FROM dbo.Realidad r WHERE r.Codigo=v.Codigo);
INSERT dbo.Mision(RealidadId,Titulo,Descripcion,TipoObjetivo,CantidadObjetivo) SELECT r.RealidadId,'Recuperar ecos','Recupera tres ecos','recoleccion',3 FROM dbo.Realidad r WHERE NOT EXISTS(SELECT 1 FROM dbo.Mision m WHERE m.RealidadId=r.RealidadId);
GO
