using BookRadar.Data;
using BookRadar.Models;
using BookRadar.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookRadar.Controllers;

public class BookController : Controller
{
    private readonly OpenLibraryClient _client;
    private readonly AppDbContext _db;

    public BookController(OpenLibraryClient client, AppDbContext db)
    {
        _client = client;
        _db = db;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Search(string autor, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(autor))
        {
            TempData["Error"] = "Debes ingresar el nombre de un autor.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            // Evitar guardar misma búsqueda en < 1 minuto
            var haceUnMin = DateTime.UtcNow.AddMinutes(-1);
            bool existeReciente = await _db.HistorialBusquedas
                .AnyAsync(h => h.Autor == autor && h.FechaConsulta >= haceUnMin, ct);

            var resultados = await _client.BuscarPorAutorAsync(autor, ct);

            if (!existeReciente && resultados.Count > 0)
            {
                var ahora = DateTime.UtcNow;

                // Inserta uno por uno para evitar concurrencia en el mismo DbContext
                foreach (var r in resultados)
                {
                    await _db.Database.ExecuteSqlInterpolatedAsync($@"
                EXEC dbo.InsertarHistorial 
                 @Autor={autor}, 
                 @Titulo={r.Titulo}, 
                 @AnioPublicacion={r.Anio}, 
                 @Editorial={r.Editorial}, 
                 @FechaConsulta={ahora}", ct);  
                }
            }


            return View("Resultados", resultados);
        }
        catch
        {
            TempData["Error"] = "No fue posible consultar o guardar en este momento. Intenta nuevamente.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Historial()
    {
        var data = await _db.HistorialBusquedas
            .OrderByDescending(h => h.FechaConsulta)
            .Take(200)
            .ToListAsync();

        return View(data);
    }

}
