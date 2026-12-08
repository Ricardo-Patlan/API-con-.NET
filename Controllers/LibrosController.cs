using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DTOs;
using ProyectoFinal.Services;

namespace ProyectoFinal.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LibrosController : ControllerBase
{
    private readonly IValidator<LibroInsertDto> _insertValidator;
    private readonly IValidator<LibroUpdateDto> _updateValidator;
    private readonly ICommonService<LibroDto, LibroInsertDto, LibroUpdateDto> _service;

    public LibrosController(
        IValidator<LibroInsertDto> insertValidator,
        IValidator<LibroUpdateDto> updateValidator,
        [FromKeyedServices("libro")] ICommonService<LibroDto, LibroInsertDto, LibroUpdateDto> service)
    {
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LibroDto>>> Get() =>
        Ok(await _service.Get());

    [HttpGet("{id}")]
    public async Task<ActionResult<LibroDto>> GetById(int id)
    {
        var libro = await _service.GetById(id);
        return libro == null ? NotFound() : Ok(libro);
    }

    [HttpPost]
    public async Task<ActionResult<LibroDto>> Add(LibroInsertDto insertDto)
    {
        var validacion = await _insertValidator.ValidateAsync(insertDto);
        if (!validacion.IsValid)
        {
            return BadRequest(validacion.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        var libro = await _service.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = libro.LibroId }, libro);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<LibroDto>> Update(int id, LibroUpdateDto updateDto)
    {
        var validacion = await _updateValidator.ValidateAsync(updateDto);
        if (!validacion.IsValid)
        {
            return BadRequest(validacion.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        var libro = await _service.Update(id, updateDto);
        return libro == null ? NotFound() : Ok(libro);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<LibroDto>> Delete(int id)
    {
        var libro = await _service.Delete(id);
        return libro == null ? NotFound() : Ok(libro);
    }
}
