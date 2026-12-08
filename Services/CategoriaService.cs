using ProyectoFinal.DTOs;
using ProyectoFinal.Models;
using ProyectoFinal.Repository;

namespace ProyectoFinal.Services;

public class CategoriaService : ICommonService<CategoriaDto, CategoriaInsertDto, CategoriaUpdateDto>
{
    private readonly IRepository<Categoria> _repository;

    public CategoriaService(IRepository<Categoria> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CategoriaDto>> Get()
    {
        var lista = await _repository.Get();
        return lista.Select(ToDto);
    }

    public async Task<CategoriaDto?> GetById(int id)
    {
        var categoria = await _repository.GetById(id);
        return categoria == null ? null : ToDto(categoria);
    }

    public async Task<CategoriaDto> Add(CategoriaInsertDto insertDto)
    {
        var categoria = new Categoria
        {
            Nombre = insertDto.Nombre,
            Descripcion = insertDto.Descripcion
        };

        await _repository.Add(categoria);
        await _repository.Save();

        return ToDto(categoria);
    }

    public async Task<CategoriaDto?> Update(int id, CategoriaUpdateDto updateDto)
    {
        var categoria = await _repository.GetById(id);
        if (categoria == null)
        {
            return null;
        }

        categoria.Nombre = updateDto.Nombre;
        categoria.Descripcion = updateDto.Descripcion;

        _repository.Update(categoria);
        await _repository.Save();

        return ToDto(categoria);
    }

    public async Task<CategoriaDto?> Delete(int id)
    {
        var categoria = await _repository.GetById(id);
        if (categoria == null)
        {
            return null;
        }

        _repository.Delete(categoria);
        await _repository.Save();

        return ToDto(categoria);
    }

    private static CategoriaDto ToDto(Categoria categoria) => new()
    {
        CategoriaId = categoria.CategoriaId,
        Nombre = categoria.Nombre,
        Descripcion = categoria.Descripcion
    };
}
