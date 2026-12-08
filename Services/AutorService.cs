using ProyectoFinal.DTOs;
using ProyectoFinal.Models;
using ProyectoFinal.Repository;

namespace ProyectoFinal.Services;

public class AutorService : ICommonService<AutorDto, AutorInsertDto, AutorUpdateDto>
{
    private readonly IRepository<Autor> _repository;

    public AutorService(IRepository<Autor> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<AutorDto>> Get()
    {
        var lista = await _repository.Get();
        return lista.Select(ToDto);
    }

    public async Task<AutorDto?> GetById(int id)
    {
        var autor = await _repository.GetById(id);
        return autor == null ? null : ToDto(autor);
    }

    public async Task<AutorDto> Add(AutorInsertDto insertDto)
    {
        var autor = new Autor
        {
            Nombre = insertDto.Nombre,
            Nacionalidad = insertDto.Nacionalidad,
            FechaNacimiento = insertDto.FechaNacimiento
        };

        await _repository.Add(autor);
        await _repository.Save();

        return ToDto(autor);
    }

    public async Task<AutorDto?> Update(int id, AutorUpdateDto updateDto)
    {
        var autor = await _repository.GetById(id);
        if (autor == null)
        {
            return null;
        }

        autor.Nombre = updateDto.Nombre;
        autor.Nacionalidad = updateDto.Nacionalidad;
        autor.FechaNacimiento = updateDto.FechaNacimiento;

        _repository.Update(autor);
        await _repository.Save();

        return ToDto(autor);
    }

    public async Task<AutorDto?> Delete(int id)
    {
        var autor = await _repository.GetById(id);
        if (autor == null)
        {
            return null;
        }

        _repository.Delete(autor);
        await _repository.Save();

        return ToDto(autor);
    }

    private static AutorDto ToDto(Autor autor) => new()
    {
        AutorId = autor.AutorId,
        Nombre = autor.Nombre,
        Nacionalidad = autor.Nacionalidad,
        FechaNacimiento = autor.FechaNacimiento
    };
}
