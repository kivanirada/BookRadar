# BookRadar — Prueba Técnica Fullstack Ssr

Aplicación **ASP.NET Core MVC (.NET 8)** que busca libros por autor usando la API pública de **Open Library**, muestra los resultados y guarda un **historial** en **SQL Server**.

## Requisitos
- Visual Studio 2022 (o .NET 8 SDK)
- SQL Server (LocalDB/Express/Server)
- (Opcional) SSMS para ejecutar scripts SQL

## Configuración

1. **Clonar el repo**
   ```bash
   git clone https://github.com/kivanirada/BookRadar.git
   cd BookRadar
   ```

2. **Base de datos**
   - Ejecutar en SQL Server:
     - `sql/01_schema.sql`  ➜ crea BD y tabla `dbo.HistorialBusquedas` (con índice).
     - `sql/02_insert_sp.sql` ➜ crea el SP `dbo.InsertarHistorial` (opcional pero usado por el proyecto).
   - Verificar que la BD sea `BookRadarDb`.

3. **Cadena de conexión**
   - Editar `appsettings.json`:
     ```json
     "ConnectionStrings": {
       "DefaultConnection": "Server=<SERVIDOR>;Database=BookRadarDb;User Id=<usuario>;Password=<clave>;MultipleActiveResultSets=True;TrustServerCertificate=True"
     }
     ```
   - ⚠️ No subas credenciales reales. Puedes usar **user-secrets**:
     ```bash
     dotnet user-secrets init
     dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=BookRadarDb;Trusted_Connection=True;TrustServerCertificate=True"
     ```

## Ejecutar

- Desde Visual Studio: **F5** (proyecto `BookRadar`).
- Desde CLI:
  ```bash
  dotnet run
  ```
- Rutas:
  - **/Book/Index** → Formulario de búsqueda por autor.
  - **/Book/Resultados** → Tabla con Título / Año / Editorial.
  - **/Book/Historial** → Tabla con historial guardado (Autor, Título, Año, Editorial, Fecha).
- Prueba rápida de la API:  
  `https://openlibrary.org/search.json?author=Gabriel%20Garcia%20Marquez`

## Qué hace la app

- Busca libros por **autor** (Open Library).
- Mapea la respuesta a un modelo simple: `Titulo`, `Anio` (`first_publish_year`), `Editorial` (primer elemento de `publisher[]` si existe).
- **Guarda** cada resultado en `dbo.HistorialBusquedas` con:
  - `Autor`, `Titulo`, `AnioPublicacion`, `Editorial`, `FechaConsulta (UTC)`
- **Evita duplicados**: no guarda la misma búsqueda si se hizo hace **< 1 minuto**.
- UI con **Bootstrap 5** (navbar, cards, tablas, badges, etc.).

## Decisiones de diseño

- **MVC** (.NET 8) con **vistas Razor fuertemente tipadas**.
- **HttpClient** encapsulado en `Services/OpenLibraryClient.cs`.
- **EF Core (DbContext)** para acceso a datos (`Data/AppDbContext.cs`).
- Inserción vía **Stored Procedure** `dbo.InsertarHistorial` (desde EF con `ExecuteSqlInterpolatedAsync`).
- Anti-duplicados por **consulta previa** en EF (último minuto).
- **Bootstrap 5** para una interfaz limpia y consistente.

## Estructura principal

```
BookRadar/
├─ Controllers/
│  └─ BookController.cs
├─ Services/
│  └─ OpenLibraryClient.cs
├─ Data/
│  └─ AppDbContext.cs
├─ Models/
│  ├─ HistorialBusqueda.cs
│  └─ OpenLibraryDtos.cs
├─ Views/
│  └─ Book/
│     ├─ Index.cshtml
│     ├─ Resultados.cshtml
│     └─ Historial.cshtml
├─ wwwroot/ (Bootstrap, jQuery validate, css/js)
├─ sql/
│  ├─ 01_schema.sql
│  └─ 02_insert_sp.sql
├─ appsettings.json
└─ README.md
```

## Scripts SQL

**`sql/01_schema.sql`** (crea BD, tabla e índice)
```sql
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
```

**`sql/02_insert_sp.sql`** (SP de inserción)
```sql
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
```

## Validaciones y manejo de errores

- Requerido de autor en el formulario (+ placeholder).
- Manejo de errores con `TempData` y alertas Bootstrap.
- Mensajes amigables si falla API o BD.
- (En desarrollo) acciones `PingDb` y `PingSp` para diagnóstico (pueden dejarse comentadas).

## Mejoras futuras

- Paginación/filtrado en Resultados e Historial.
- Cache de resultados recientes (MemoryCache/Redis).
- Tests unitarios para `OpenLibraryClient`.
- Capa de repositorio/servicios con interfaces.
- Migrations EF Core (si el entorno de evaluación permite `dotnet-ef`).
- TVP (table-valued parameter) para insertar en lote con un solo SP.

## Sustentación (guía breve)

- Flujo: **UI** → `BookController` → `OpenLibraryClient` (API) → mapeo DTO → **SP** (insert) → `Historial`.
- Justificar **SP vs AddRange**: control fino en SQL, fácil de revisar por DBAs, sumó puntos extra.
- Anti-duplicados: consulta previa por autor + fecha (último minuto).
- UI: Bootstrap, componentes simples y claros; layout responsivo.
- Seguridad: no exponer credenciales en el repo (user-secrets / variables de entorno).

---

## Licencia
Uso académico/demostrativo para la prueba técnica.
