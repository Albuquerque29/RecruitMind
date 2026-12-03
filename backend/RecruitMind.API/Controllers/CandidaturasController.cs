using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitMind.Application.DTOs.Candidaturas;
using RecruitMind.Application.Interfaces;

namespace RecruitMind.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CandidaturasController : ControllerBase
{
    private readonly ICandidaturaService _candidaturaService;

    public CandidaturasController(ICandidaturaService candidaturaService)
    {
        _candidaturaService = candidaturaService;
    }

    private Guid ObterEmpresaId()
    {
        var claim = User.FindFirstValue("empresa_id");
        if (!Guid.TryParse(claim, out var empresaId))
            throw new UnauthorizedAccessException("Empresa não identificada.");
        return empresaId;
    }

    private Guid ObterUsuarioId()
    {
        var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(sub, out var usuarioId))
            throw new UnauthorizedAccessException("Usuário não identificado.");
        return usuarioId;
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] Guid? vagaId)
    {
        var resultado = await _candidaturaService.ListarAsync(ObterEmpresaId(), vagaId);
        return Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> Enviar(
        [FromForm] Guid vagaId,
        [FromForm] string nome,
        [FromForm] string? email,
        [FromForm] string? telefone,
        IFormFile arquivo)
    {
        if (arquivo is null || arquivo.Length == 0)
        {
            return BadRequest(new { mensagem = "Envie um arquivo de currículo (PDF ou DOCX)." });
        }

        try
        {
            await using var stream = arquivo.OpenReadStream();
            var criada = await _candidaturaService.EnviarCandidaturaAsync(
                ObterEmpresaId(),
                vagaId,
                nome,
                email,
                telefone,
                stream,
                arquivo.FileName,
                arquivo.ContentType);

            return Created(string.Empty, criada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AtualizarStatus(Guid id, [FromBody] AtualizarStatusCandidaturaRequest request)
    {
        try
        {
            var atualizada = await _candidaturaService.AtualizarStatusAsync(
                id, ObterEmpresaId(), ObterUsuarioId(), request);
            if (atualizada is null) return NotFound();
            return Ok(atualizada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPost("{id:guid}/reprocessar")]
    public async Task<IActionResult> Reprocessar(Guid id)
    {
        var ok = await _candidaturaService.ReprocessarAsync(id, ObterEmpresaId());
        if (!ok) return NotFound();
        return Accepted(new { mensagem = "Currículo reenviado para análise." });
    }
}
