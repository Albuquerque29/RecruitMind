using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitMind.Application.DTOs.Pipeline;
using RecruitMind.Application.Interfaces;

namespace RecruitMind.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PipelineController : ControllerBase
{
    private readonly IPipelineService _pipelineService;

    public PipelineController(IPipelineService pipelineService)
    {
        _pipelineService = pipelineService;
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

    [HttpGet("candidaturas/{id:guid}")]
    public async Task<IActionResult> ObterDetalhe(Guid id)
    {
        var detalhe = await _pipelineService.ObterDetalheAsync(id, ObterEmpresaId());
        if (detalhe is null) return NotFound();
        return Ok(detalhe);
    }

    [HttpPost("candidaturas/{id:guid}/entrevistas")]
    public async Task<IActionResult> AgendarEntrevista(Guid id, [FromBody] CriarEntrevistaRequest request)
    {
        var criada = await _pipelineService.AgendarEntrevistaAsync(
            id, ObterEmpresaId(), ObterUsuarioId(), request);
        if (criada is null) return NotFound();
        return Created(string.Empty, criada);
    }

    [HttpPost("candidaturas/{id:guid}/observacoes")]
    public async Task<IActionResult> AdicionarObservacao(Guid id, [FromBody] CriarObservacaoRequest request)
    {
        try
        {
            var criada = await _pipelineService.AdicionarObservacaoAsync(
                id, ObterEmpresaId(), ObterUsuarioId(), request);
            if (criada is null) return NotFound();
            return Created(string.Empty, criada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpGet("relatorios")]
    public async Task<IActionResult> ObterRelatorios()
    {
        var resumo = await _pipelineService.ObterRelatoriosAsync(ObterEmpresaId());
        return Ok(resumo);
    }

    [HttpPatch("entrevistas/{entrevistaId:guid}/status")]
    public async Task<IActionResult> AtualizarStatusEntrevista(
        Guid entrevistaId,
        [FromBody] AtualizarStatusEntrevistaRequest request)
    {
        try
        {
            var atualizada = await _pipelineService.AtualizarStatusEntrevistaAsync(
                entrevistaId, ObterEmpresaId(), request.Status);
            if (atualizada is null) return NotFound();
            return Ok(atualizada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPatch("candidaturas/{id:guid}/revisao")]
    public async Task<IActionResult> RevisarAnalise(Guid id, [FromBody] RevisarAnaliseRequest request)
    {
        try
        {
            var atualizada = await _pipelineService.RevisarAnaliseAsync(
                id, ObterEmpresaId(), ObterUsuarioId(), request);
            if (atualizada is null) return NotFound();
            return Ok(atualizada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
