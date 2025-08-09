USE BookRadarDb;
GO
IF OBJECT_ID('dbo.InsertarHistorial','P') IS NOT NULL
  DROP PROCEDURE dbo.InsertarHistorial;
GO
CREATE PROCEDURE dbo.InsertarHistorial
  @Autor NVARCHAR(200),
  @Titulo NVARCHAR(500),
  @AnioPublicacion INT = NULL,
  @Editorial NVARCHAR(300) = NULL,
  @FechaConsulta DATETIME
AS
BEGIN
  SET NOCOUNT ON;
  INSERT INTO dbo.HistorialBusquedas(Autor,Titulo,AnioPublicacion,Editorial,FechaConsulta)
  VALUES(@Autor,@Titulo,@AnioPublicacion,@Editorial,@FechaConsulta);
END
GO
