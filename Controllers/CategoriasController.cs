using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DTOs;
using ProyectoFinal.Services;

namespace ProyectoFinal.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriasController : ControllerBase
{
    private readonly IValidator<CategoriaInsertDto> _insertValidator;
    private readonly IValidator<CategoriaUpdateDto> _updateValidator;
    private readonly ICommonService<CategoriaDto, CategoriaInsertDto, CategoriaUpdateDto> _service;

    public CategoriasController(
        IValidator<CategoriaInsertDto> insertValidator,
        IValidator<CategoriaUpdateDto> updateValidator,
        [FromKeyedServices("categoria")] ICommonService<CategoriaDto, CategoriaInsertDto, CategoriaUpdateDto> service)
    {
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> Get() =>
        Ok(await _service.Get());

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoriaDto>> GetById(int id)
    {
        var categoria = await _service.GetById(id);
        return categoria == null ? NotFound() : Ok(categoria);
    }

    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> Add(CategoriaInsertDto insertDto)
    {
        var validacion = await _insertValidator.ValidateAsync(insertDto);
        if (!validacion.IsValid)
        {
            return BadRequest(validacion.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        var categoria = await _service.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = categoria.CategoriaId }, categoria);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CategoriaDto>> Update(int id, CategoriaUpdateDto updateDto)
    {
        var validacion = await _updateValidator.ValidateAsync(updateDto);
        if (!validacion.IsValid)
        {
            return BadRequest(validacion.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        var categoria = await _service.Update(id, updateDto);
        return categoria == null ? NotFound() : Ok(categoria);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<CategoriaDto>> Delete(int id)
    {
        var categoria = await _service.Delete(id);
        return categoria == null ? NotFound() : Ok(categoria);
    }
}
