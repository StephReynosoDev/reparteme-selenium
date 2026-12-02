using Microsoft.AspNetCore.Mvc;
using Reparteme.Api.DTOs;
using Reparteme.Dominio.Interfaces;

namespace Reparteme.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUsuarioRepositorio _repositorio;

    public AuthController(IUsuarioRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    [HttpPost("login")]
    public async Task<ActionResult> Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NombreUsuario) || string.IsNullOrWhiteSpace(request.Contrasena))
        {
            return BadRequest("Usuario y contrasena son obligatorios.");
        }

        var usuario = await _repositorio.ObtenerPorNombreUsuario(request.NombreUsuario);

        if (usuario == null || !BCrypt.Net.BCrypt.Verify(request.Contrasena, usuario.ContrasenaHash))
            return Unauthorized("Usuario o contrasena incorrectos.");

        if (!usuario.Activo)
            return Unauthorized("Este usuario esta desactivado.");

        return Ok(new { nombreCompleto = usuario.NombreCompleto });
    }
 
}
