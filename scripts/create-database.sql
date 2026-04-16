IF DB_ID(N'AutosDb') IS NULL
BEGIN
    CREATE DATABASE AutosDb;
END
GO

USE AutosDb;
GO

IF OBJECT_ID(N'dbo.Autos', N'U') IS NOT NULL
    DROP TABLE dbo.Autos;
GO

CREATE TABLE dbo.Autos
(
    Id                 INT             IDENTITY(1,1) NOT NULL,
    Marca              NVARCHAR(50)    NOT NULL,
    Modelo             NVARCHAR(50)    NOT NULL,
    Anio               INT             NOT NULL,
    TipoAuto           NVARCHAR(30)    NOT NULL,
    CantidadAsientos   INT             NOT NULL,
    Color              NVARCHAR(30)    NOT NULL,
    Precio             DECIMAL(18, 2)  NOT NULL DEFAULT (0),
    Activo             BIT             NOT NULL DEFAULT (1),
    FechaCreacion      DATETIME2(7)    NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Autos PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT CK_Autos_Anio CHECK (Anio BETWEEN 1900 AND 2100),
    CONSTRAINT CK_Autos_Asientos CHECK (CantidadAsientos BETWEEN 1 AND 20),
    CONSTRAINT CK_Autos_Precio CHECK (Precio >= 0)
);
GO

CREATE INDEX IX_Autos_Marca ON dbo.Autos(Marca);
CREATE INDEX IX_Autos_Anio  ON dbo.Autos(Anio);
GO

INSERT INTO dbo.Autos (Marca, Modelo, Anio, TipoAuto, CantidadAsientos, Color, Precio, Activo)
VALUES
    (N'Toyota',     N'Corolla',  2022, N'Sedan',     5, N'Blanco',    18500.00, 1),
    (N'Ford',       N'Ranger',   2023, N'Pickup',    5, N'Negro',     32000.00, 1),
    (N'Volkswagen', N'Gol',      2020, N'Hatchback', 5, N'Rojo',      12000.00, 1),
    (N'Chevrolet',  N'Tracker',  2024, N'SUV',       5, N'Gris',      27500.00, 1),
    (N'Honda',      N'Civic',    2021, N'Sedan',     5, N'Azul',      20500.00, 1);
GO

SELECT * FROM dbo.Autos;
GO
