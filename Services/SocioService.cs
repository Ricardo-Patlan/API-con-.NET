using ProyectoFinal.DTOs;
using ProyectoFinal.Models;
using ProyectoFinal.Repository;

namespace ProyectoFinal.Services;

public class SocioService : ICommonService<SocioDto, SocioInsertDto, SocioUpdateDto>
{
    private readonly IRepository<Socio> _repository;

    public SocioService(IRepository<Socio> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<SocioDto>> Get()
    {
        var lista = await _repository.Get();
        return lista.Select(ToDto);
    }

    public async Task<SocioDto?> GetById(int id)
    {
        var socio = await _repository.GetById(id);
        return socio == null ? null : ToDto(socio);
    }

    public async Task<SocioDto> Add(SocioInsertDto insertDto)
    {
        var socio = new Socio
        {
            Nombre = insertDto.Nombre,
            Email = insertDto.Email,
            Telefono = insertDto.Telefono,
            FechaRegistro = insertDto.FechaRegistro
        };

        await _repository.Add(socio);
        await _repository.Save();

        return ToDto(socio);
    }

    public async Task<SocioDto?> Update(int id, SocioUpdateDto updateDto)
    {
        var socio = await _repository.GetById(id);
        if (socio == null)
        {
            return null;
        }

        socio.Nombre = updateDto.Nombre;
        socio.Email = updateDto.Email;
        socio.Telefono = updateDto.Telefono;
        socio.FechaRegistro = updateDto.FechaRegistro;

        _repository.Update(socio);
        await _repository.Save();

        return ToDto(socio);
    }

    public async Task<SocioDto?> Delete(int id)
    {
        var socio = await _repository.GetById(id);
        if (socio == null)
        {
            return null;
        }

        _repository.Delete(socio);
        await _repository.Save();

        return ToDto(socio);
    }

    private static SocioDto ToDto(Socio socio) => new()
    {
        SocioId = socio.SocioId,
        Nombre = socio.Nombre,
        Email = socio.Email,
        Telefono = socio.Telefono,
        FechaRegistro = socio.FechaRegistro
    };
}
