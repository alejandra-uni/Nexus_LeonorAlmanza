/* NEXUS - Base de datos inicial
   Ejecutar completo en SQL Server Management Studio (SSMS).
*/
IF DB_ID(N'NexusDB') IS NULL
    CREATE DATABASE NexusDB;
GO
USE NexusDB;
GO

IF OBJECT_ID('dbo.Inventario','U') IS NOT NULL DROP TABLE dbo.Inventario;
IF OBJECT_ID('dbo.ProgresoMision','U') IS NOT NULL DROP TABLE dbo.ProgresoMision;
IF OBJECT_ID('dbo.Partida','U') IS NOT NULL DROP TABLE dbo.Partida;
IF OBJECT_ID('dbo.Mision','U') IS NOT NULL DROP TABLE dbo.Mision;
IF OBJECT_ID('dbo.Recurso','U') IS NOT NULL DROP TABLE dbo.Recurso;
IF OBJECT_ID('dbo.Cadete','U') IS NOT NULL DROP TABLE dbo.Cadete;
IF OBJECT_ID('dbo.Realidad','U') IS NOT NULL DROP TABLE dbo.Realidad;
GO

CREATE TABLE dbo.Realidad(
    RealidadId INT IDENTITY(1,1) PRIMARY KEY,
    Codigo NVARCHAR(20) NOT NULL UNIQUE,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(300) NOT NULL,
    Disponible BIT NOT NULL DEFAULT 1
);

CREATE TABLE dbo.Cadete(
    CadeteId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Edad INT NOT NULL CHECK(Edad BETWEEN 1 AND 99),
    Energia INT NOT NULL CHECK(Energia BETWEEN 0 AND 100),
    Estabilidad INT NOT NULL CHECK(Estabilidad BETWEEN 0 AND 100),
    RealidadActualId INT NULL REFERENCES dbo.Realidad(RealidadId),
    FechaRegistro DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);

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

CREATE TABLE dbo.Mision(
    MisionId INT IDENTITY(1,1) PRIMARY KEY,
    RealidadId INT NOT NULL REFERENCES dbo.Realidad(RealidadId),
    Titulo NVARCHAR(120) NOT NULL,
    Descripcion NVARCHAR(300) NOT NULL,
    TipoObjetivo NVARCHAR(50) NOT NULL,
    CantidadObjetivo INT NOT NULL DEFAULT 3,
    Recompensa NVARCHAR(150) NULL
);

CREATE TABLE dbo.ProgresoMision(
    ProgresoMisionId INT IDENTITY(1,1) PRIMARY KEY,
    PartidaId INT NOT NULL REFERENCES dbo.Partida(PartidaId),
    MisionId INT NOT NULL REFERENCES dbo.Mision(MisionId),
    CantidadActual INT NOT NULL DEFAULT 0 CHECK(CantidadActual>=0),
    Estado NVARCHAR(20) NOT NULL DEFAULT 'disponible',
    FechaCompletada DATETIME2 NULL,
    CONSTRAINT UQ_Progreso_Partida_Mision UNIQUE(PartidaId,MisionId)
);

CREATE TABLE dbo.Recurso(
    RecursoId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NULL,
    Tipo NVARCHAR(50) NOT NULL
);

CREATE TABLE dbo.Inventario(
    InventarioId INT IDENTITY(1,1) PRIMARY KEY,
    PartidaId INT NOT NULL REFERENCES dbo.Partida(PartidaId),
    RecursoId INT NOT NULL REFERENCES dbo.Recurso(RecursoId),
    Cantidad INT NOT NULL DEFAULT 0 CHECK(Cantidad>=0),
    CONSTRAINT UQ_Inventario_Partida_Recurso UNIQUE(PartidaId,RecursoId)
);
GO

INSERT INTO dbo.Realidad(Codigo,Nombre,Descripcion) VALUES
('IRIS-07','Valle de Cristal','Formaciones luminosas y cristales de energía.'),
('IRIS-12','Sector Abisal','Zona profunda con señales desconocidas.'),
('IRIS-21','Zona de Interferencia','Realidad afectada por interferencias.');

INSERT INTO dbo.Mision(RealidadId,Titulo,Descripcion,TipoObjetivo,CantidadObjetivo)
SELECT RealidadId,'Recolectar cristales','Reúne tres recursos para completar la exploración.','recoleccion',3
FROM dbo.Realidad;

INSERT INTO dbo.Recurso(Nombre,Descripcion,Tipo) VALUES
('Cristal de energía','Fragmento energético recuperable en exploración.','energia'),
('Señal IRIS','Registro de señal detectada.','datos'),
('Fragmento dimensional','Material de una realidad alterna.','dimensional');
GO

SELECT 'NEXUS DATABASE CREADA CORRECTAMENTE' AS Resultado;
SELECT * FROM dbo.Realidad;
