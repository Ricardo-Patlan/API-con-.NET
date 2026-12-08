using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DTOs;
using ProyectoFinal.Services;

namespace ProyectoFinal.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PrestamosController : ControllerBase
{
    private readonly IValidator<PrestamoInsertDto> _insertValidator;
    private readonly IValidator<PrestamoUpdateDto> _updateValidator;
    private readonly ICommonService<PrestamoDto, PrestamoInsertDto, PrestamoUpdateDto> _service;

    public PrestamosController(
        IValidator<PrestamoInsertDto> insertValidator,
        IValidator<PrestamoUpdateDto> updateValidator,
        [FromKeyedServices("prestamo")] ICommonService<PrestamoDto, PrestamoInsertDto, PrestamoUpdateDto> service)
    {
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PrestamoDto>>> Get() =>
        Ok(await _service.Get());

    [HttpGet("{id}")]
    public async Task<ActionResult<PrestamoDto>> GetById(int id)
    {
        var prestamo = await _service.GetById(id);
        return prestamo == null ? NotFound() : Ok(prestamo);
    }

    [HttpPost]
    public async Task<ActionResult<PrestamoDto>> Add(PrestamoInsertDto insertDto)
    {
        var validacion = await _insertValidator.ValidateAsync(insertDto);
        if (!validacion.IsValid)
        {
            return BadRequest(validacion.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        var prestamo = await _service.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = prestamo.PrestamoId }, prestamo);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PrestamoDto>> Update(int id, PrestamoUpdateDto updateDto)
    {
        var validacion = await _updateValidator.ValidateAsync(updateDto);
        if (!validacion.IsValid)
        {
            return BadRequest(validacion.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        var prestamo = await _service.Update(id, updateDto);
        return prestamo == null ? NotFound() : Ok(prestamo);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<PrestamoDto>> Delete(int id)
    {
        var prestamo = await _service.Delete(id);
        return prestamo == null ? NotFound() : Ok(prestamo);
    }
}
