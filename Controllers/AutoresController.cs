using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DTOs;
using ProyectoFinal.Services;

namespace ProyectoFinal.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AutoresController : ControllerBase
{
    private readonly IValidator<AutorInsertDto> _insertValidator;
    private readonly IValidator<AutorUpdateDto> _updateValidator;
    private readonly ICommonService<AutorDto, AutorInsertDto, AutorUpdateDto> _service;

    public AutoresController(
        IValidator<AutorInsertDto> insertValidator,
        IValidator<AutorUpdateDto> updateValidator,
        [FromKeyedServices("autor")] ICommonService<AutorDto, AutorInsertDto, AutorUpdateDto> service)
    {
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AutorDto>>> Get() =>
        Ok(await _service.Get());

    [HttpGet("{id}")]
    public async Task<ActionResult<AutorDto>> GetById(int id)
    {
        var autor = await _service.GetById(id);
        return autor == null ? NotFound() : Ok(autor);
    }

    [HttpPost]
    public async Task<ActionResult<AutorDto>> Add(AutorInsertDto insertDto)
    {
        var validacion = await _insertValidator.ValidateAsync(insertDto);
        if (!validacion.IsValid)
        {
            return BadRequest(validacion.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        var autor = await _service.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = autor.AutorId }, autor);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AutorDto>> Update(int id, AutorUpdateDto updateDto)
    {
        var validacion = await _updateValidator.ValidateAsync(updateDto);
        if (!validacion.IsValid)
        {
            return BadRequest(validacion.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        var autor = await _service.Update(id, updateDto);
        return autor == null ? NotFound() : Ok(autor);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<AutorDto>> Delete(int id)
    {
        var autor = await _service.Delete(id);
        return autor == null ? NotFound() : Ok(autor);
    }
}
