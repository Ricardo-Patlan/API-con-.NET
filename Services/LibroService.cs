using ProyectoFinal.DTOs;
using ProyectoFinal.Models;
using ProyectoFinal.Repository;

namespace ProyectoFinal.Services;

public class LibroService : ICommonService<LibroDto, LibroInsertDto, LibroUpdateDto>
{
    private readonly IRepository<Libro> _repository;

    public LibroService(IRepository<Libro> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<LibroDto>> Get()
    {
        var lista = await _repository.Get();
        return lista.Select(ToDto);
    }

    public async Task<LibroDto?> GetById(int id)
    {
        var libro = await _repository.GetById(id);
        return libro == null ? null : ToDto(libro);
    }

    public async Task<LibroDto> Add(LibroInsertDto insertDto)
    {
        var libro = new Libro
        {
            Titulo = insertDto.Titulo,
            Isbn = insertDto.Isbn,
            AnioPublicacion = insertDto.AnioPublicacion,
            Paginas = insertDto.Paginas,
            CategoriaId = insertDto.CategoriaId,
            AutorId = insertDto.AutorId
        };

        await _repository.Add(libro);
        await _repository.Save();

        return ToDto(libro);
    }

    public async Task<LibroDto?> Update(int id, LibroUpdateDto updateDto)
    {
        var libro = await _repository.GetById(id);
        if (libro == null)
        {
            return null;
        }

        libro.Titulo = updateDto.Titulo;
        libro.Isbn = updateDto.Isbn;
        libro.AnioPublicacion = updateDto.AnioPublicacion;
        libro.Paginas = updateDto.Paginas;
        libro.CategoriaId = updateDto.CategoriaId;
        libro.AutorId = updateDto.AutorId;

        _repository.Update(libro);
        await _repository.Save();

        return ToDto(libro);
    }

    public async Task<LibroDto?> Delete(int id)
    {
        var libro = await _repository.GetById(id);
        if (libro == null)
        {
            return null;
        }

        _repository.Delete(libro);
        await _repository.Save();

        return ToDto(libro);
    }

    private static LibroDto ToDto(Libro libro) => new()
    {
        LibroId = libro.LibroId,
        Titulo = libro.Titulo,
        Isbn = libro.Isbn,
        AnioPublicacion = libro.AnioPublicacion,
        Paginas = libro.Paginas,
        CategoriaId = libro.CategoriaId,
        AutorId = libro.AutorId
    };
}
