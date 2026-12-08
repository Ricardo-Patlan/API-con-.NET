using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DTOs;
using ProyectoFinal.Services;

namespace ProyectoFinal.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LibrosExternosController : ControllerBase
{
    private readonly IOpenLibraryService _openLibraryService;

    public LibrosExternosController(IOpenLibraryService openLibraryService)
    {
        _openLibraryService = openLibraryService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LibroExternoDto>>> Buscar(string? titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            return BadRequest(new { message = "Escribe un título para buscar." });
        }

        return Ok(await _openLibraryService.Buscar(titulo));
    }
}
