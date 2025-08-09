# BookRadar — Prueba Técnica Fullstack Ssr

Aplicación **ASP.NET Core MVC (.NET 8)** que busca libros por autor usando la API pública de **Open Library**, muestra los resultados y guarda un **historial** en **SQL Server**.

## Requisitos
- Visual Studio 2022 con .NET 8
- SQL Server (Local/Express)
- Opcional: SSMS para ejecutar scripts

## Configuración
1. Clonar el repo.
2. Crear base y tabla ejecutando `/sql/01_schema.sql` (y opcionalmente `/sql/02_insert_sp.sql`) en SQL Server.
3. Configurar cadena de conexión en `appsettings.json`:
