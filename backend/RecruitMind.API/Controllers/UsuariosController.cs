using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitMind.Application.DTOs.Usuarios;
using RecruitMind.Application.Interfaces;

namespace RecruitMind.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    private Guid ObterEmpresaId()
    {
        var claim = User.FindFirstValue("empresa_id");
        if (!Guid.TryParse(claim, out var empresaId))
            throw new UnauthorizedAccessException("Empresa não identificada.");
        return empresaId;
    }

    private bool EhAdministrador()
    {
        return string.Equals(User.FindFirstValue("perfil"), "administrador", StringComparison.OrdinalIgnoreCase);
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        if (!EhAdministrador()) return Forbid();
        var lista = await _usuarioService.ListarPorEmpresaAsync(ObterEmpresaId());
        return Ok(lista);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarUsuarioEmpresaRequest request)
    {
        if (!EhAdministrador()) return Forbid();
        try
        {
            var criado = await _usuarioService.CriarAsync(ObterEmpresaId(), request);
            return Created(string.Empty, criado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/ativo")]
    public async Task<IActionResult> AtualizarAtivo(Guid id, [FromBody] AtualizarAtivoUsuarioRequest request)
    {
        if (!EhAdministrador()) return Forbid();
        var atualizado = await _usuarioService.AtualizarAtivoAsync(id, ObterEmpresaId(), request.Ativo);
        if (atualizado is null) return NotFound();
        return Ok(atualizado);
    }
}
