using ProyectoFinal.DTOs;

namespace ProyectoFinal.Services;

public interface IOpenLibraryService
{
    Task<IEnumerable<LibroExternoDto>> Buscar(string titulo);
}
