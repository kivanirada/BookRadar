using System.Net.Http.Json;
using System.Text.Json;
using BookRadar.Models;

namespace BookRadar.Services;

public class OpenLibraryClient
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

    public OpenLibraryClient(HttpClient http)
    {
        _http = http;
        _http.BaseAddress = new Uri("https://openlibrary.org/");
        _http.Timeout = TimeSpan.FromSeconds(15);
    }

    public async Task<List<(string Titulo, int? Anio, string? Editorial)>> BuscarPorAutorAsync(string autor, CancellationToken ct = default)
    {
        var url = $"search.json?author={Uri.EscapeDataString(autor)}";
        using var resp = await _http.GetAsync(url, ct);
        resp.EnsureSuccessStatusCode();
        var data = await resp.Content.ReadFromJsonAsync<OpenLibraryResponse>(_json, ct) ?? new OpenLibraryResponse();
        return data.Docs.Select(d => (d.Title ?? "(Sin título)", d.FirstPublishYear, d.Publisher?.FirstOrDefault())).ToList();
    }
}
