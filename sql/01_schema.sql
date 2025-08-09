IF DB_ID('BookRadarDb') IS NULL CREATE DATABASE BookRadarDb;
GO
USE BookRadarDb;
GO
IF OBJECT_ID('dbo.HistorialBusquedas','U') IS NULL
BEGIN
  CREATE TABLE dbo.HistorialBusquedas(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Autor NVARCHAR(200) NOT NULL,
    Titulo NVARCHAR(500) NOT NULL,
    AnioPublicacion INT NULL,
    Editorial NVARCHAR(300) NULL,
    FechaConsulta DATETIME NOT NULL
  );
  CREATE INDEX IX_HistorialBusquedas_Autor_Fecha
  ON dbo.HistorialBusquedas(Autor,FechaConsulta);
END
GO
