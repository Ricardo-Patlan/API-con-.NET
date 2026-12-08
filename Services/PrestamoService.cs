using ProyectoFinal.DTOs;
using ProyectoFinal.Models;
using ProyectoFinal.Repository;

namespace ProyectoFinal.Services;

public class PrestamoService : ICommonService<PrestamoDto, PrestamoInsertDto, PrestamoUpdateDto>
{
    private readonly IRepository<Prestamo> _repository;

    public PrestamoService(IRepository<Prestamo> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PrestamoDto>> Get()
    {
        var lista = await _repository.Get();
        return lista.Select(ToDto);
    }

    public async Task<PrestamoDto?> GetById(int id)
    {
        var prestamo = await _repository.GetById(id);
        return prestamo == null ? null : ToDto(prestamo);
    }

    public async Task<PrestamoDto> Add(PrestamoInsertDto insertDto)
    {
        var prestamo = new Prestamo
        {
            LibroId = insertDto.LibroId,
            SocioId = insertDto.SocioId,
            FechaPrestamo = insertDto.FechaPrestamo,
            FechaLimite = insertDto.FechaLimite,
            Devuelto = insertDto.Devuelto
        };

        await _repository.Add(prestamo);
        await _repository.Save();

        return ToDto(prestamo);
    }

    public async Task<PrestamoDto?> Update(int id, PrestamoUpdateDto updateDto)
    {
        var prestamo = await _repository.GetById(id);
        if (prestamo == null)
        {
            return null;
        }

        prestamo.LibroId = updateDto.LibroId;
        prestamo.SocioId = updateDto.SocioId;
        prestamo.FechaPrestamo = updateDto.FechaPrestamo;
        prestamo.FechaLimite = updateDto.FechaLimite;
        prestamo.Devuelto = updateDto.Devuelto;

        _repository.Update(prestamo);
        await _repository.Save();

        return ToDto(prestamo);
    }

    public async Task<PrestamoDto?> Delete(int id)
    {
        var prestamo = await _repository.GetById(id);
        if (prestamo == null)
        {
            return null;
        }

        _repository.Delete(prestamo);
        await _repository.Save();

        return ToDto(prestamo);
    }

    private static PrestamoDto ToDto(Prestamo prestamo) => new()
    {
        PrestamoId = prestamo.PrestamoId,
        LibroId = prestamo.LibroId,
        SocioId = prestamo.SocioId,
        FechaPrestamo = prestamo.FechaPrestamo,
        FechaLimite = prestamo.FechaLimite,
        Devuelto = prestamo.Devuelto
    };
}
