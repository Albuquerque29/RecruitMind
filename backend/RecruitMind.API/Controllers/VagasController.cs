using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitMind.Application.DTOs.Vagas;
using RecruitMind.Application.Interfaces;

namespace RecruitMind.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class VagasController : ControllerBase
{
    private readonly IVagaService _vagaService;

    public VagasController(IVagaService vagaService)
    {
        _vagaService = vagaService;
    }

    private Guid ObterEmpresaId()
    {
        var claim = User.FindFirstValue("empresa_id");
        if (!Guid.TryParse(claim, out var empresaId))
        {
            throw new UnauthorizedAccessException("Empresa não identificada no token.");
        }
        return empresaId;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var vagas = await _vagaService.ListarPorEmpresaAsync(ObterEmpresaId());
        return Ok(vagas);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var vaga = await _vagaService.ObterPorIdAsync(id, ObterEmpresaId());
        if (vaga is null) return NotFound();
        return Ok(vaga);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarVagaRequest request)
    {
        try
        {
            var criada = await _vagaService.CriarAsync(ObterEmpresaId(), request);
            return CreatedAtAction(nameof(ObterPorId), new { id = criada.VagaId }, criada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AtualizarStatus(Guid id, [FromBody] AtualizarStatusVagaRequest request)
    {
        try
        {
            var atualizada = await _vagaService.AtualizarStatusAsync(id, ObterEmpresaId(), request.Status);
            if (atualizada is null) return NotFound();
            return Ok(atualizada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var removida = await _vagaService.ExcluirAsync(id, ObterEmpresaId());
        if (!removida) return NotFound();
        return NoContent();
    }
}
