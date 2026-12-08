using System.Text.Json;
using ProyectoFinal.DTOs;

namespace ProyectoFinal.Services;

public class OpenLibraryService : IOpenLibraryService
{
    private static readonly JsonSerializerOptions Opciones = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    private readonly HttpClient _httpClient;

    public OpenLibraryService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<LibroExternoDto>> Buscar(string titulo)
    {
        var respuesta = await _httpClient.GetAsync($"search.json?title={Uri.EscapeDataString(titulo)}&limit=10");
        respuesta.EnsureSuccessStatusCode();

        var json = await respuesta.Content.ReadAsStringAsync();
        var resultado = JsonSerializer.Deserialize<RespuestaOpenLibrary>(json, Opciones);

        return resultado?.Docs.Select(d => new LibroExternoDto
        {
            Titulo = d.Title,
            Autor = d.AuthorName.FirstOrDefault() ?? "Desconocido",
            AnioPublicacion = d.FirstPublishYear
        }) ?? [];
    }

    private class RespuestaOpenLibrary
    {
        public List<DocumentoOpenLibrary> Docs { get; set; } = [];
    }

    private class DocumentoOpenLibrary
    {
        public string Title { get; set; } = string.Empty;
        public List<string> AuthorName { get; set; } = [];
        public int? FirstPublishYear { get; set; }
    }
}
