using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DTOs;
using ProyectoFinal.Services;

namespace ProyectoFinal.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IValidator<LoginDto> _loginValidator;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;

    public AuthController(IValidator<LoginDto> loginValidator, ITokenService tokenService, IConfiguration configuration)
    {
        _loginValidator = loginValidator;
        _tokenService = tokenService;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login(LoginDto loginDto)
    {
        var validacion = await _loginValidator.ValidateAsync(loginDto);
        if (!validacion.IsValid)
        {
            return BadRequest(validacion.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        if (loginDto.User != _configuration["Auth:User"] || loginDto.Password != _configuration["Auth:Password"])
        {
            return Unauthorized(new { message = "Usuario o contraseña incorrectos." });
        }

        return Ok(new TokenDto { Token = _tokenService.GenerarToken(loginDto.User) });
    }
}
