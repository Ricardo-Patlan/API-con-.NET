using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DTOs;
using ProyectoFinal.Services;

namespace ProyectoFinal.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SociosController : ControllerBase
{
    private readonly IValidator<SocioInsertDto> _insertValidator;
    private readonly IValidator<SocioUpdateDto> _updateValidator;
    private readonly ICommonService<SocioDto, SocioInsertDto, SocioUpdateDto> _service;

    public SociosController(
        IValidator<SocioInsertDto> insertValidator,
        IValidator<SocioUpdateDto> updateValidator,
        [FromKeyedServices("socio")] ICommonService<SocioDto, SocioInsertDto, SocioUpdateDto> service)
    {
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SocioDto>>> Get() =>
        Ok(await _service.Get());

    [HttpGet("{id}")]
    public async Task<ActionResult<SocioDto>> GetById(int id)
    {
        var socio = await _service.GetById(id);
        return socio == null ? NotFound() : Ok(socio);
    }

    [HttpPost]
    public async Task<ActionResult<SocioDto>> Add(SocioInsertDto insertDto)
    {
        var validacion = await _insertValidator.ValidateAsync(insertDto);
        if (!validacion.IsValid)
        {
            return BadRequest(validacion.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        var socio = await _service.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = socio.SocioId }, socio);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SocioDto>> Update(int id, SocioUpdateDto updateDto)
    {
        var validacion = await _updateValidator.ValidateAsync(updateDto);
        if (!validacion.IsValid)
        {
            return BadRequest(validacion.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        var socio = await _service.Update(id, updateDto);
        return socio == null ? NotFound() : Ok(socio);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<SocioDto>> Delete(int id)
    {
        var socio = await _service.Delete(id);
        return socio == null ? NotFound() : Ok(socio);
    }
}
