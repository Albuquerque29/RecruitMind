using Microsoft.EntityFrameworkCore;
using RecruitMind.Application.DTOs.Pipeline;
using RecruitMind.Application.Interfaces;
using RecruitMind.Domain.Entities;
using RecruitMind.Infrastructure.Persistence;

namespace RecruitMind.Infrastructure.Repositories;

public class PipelineRepository : IPipelineRepository
{
    private readonly RecruitMindDbContext _context;

    public PipelineRepository(RecruitMindDbContext context)
    {
        _context = context;
    }

    public Task<Candidatura?> ObterDetalheCandidaturaAsync(Guid candidaturaId, Guid empresaId)
    {
        return _context.Candidaturas
            .Include(c => c.Vaga)
            .Include(c => c.Candidato)
            .Include(c => c.Curriculo)
            .Include(c => c.AnaliseCompatibilidade)
            .Include(c => c.Entrevistas)
                .ThenInclude(e => e.Usuario)
            .Include(c => c.HistoricosStatus)
                .ThenInclude(h => h.Usuario)
            .Include(c => c.Observacoes)
                .ThenInclude(o => o.Usuario)
            .FirstOrDefaultAsync(c => c.CandidaturaId == candidaturaId && c.Vaga.EmpresaId == empresaId);
    }

    public Task<Entrevista?> ObterEntrevistaAsync(Guid entrevistaId, Guid empresaId)
    {
        return _context.Entrevistas
            .Include(e => e.Candidatura)
                .ThenInclude(c => c.Vaga)
            .FirstOrDefaultAsync(e => e.EntrevistaId == entrevistaId && e.Candidatura.Vaga.EmpresaId == empresaId);
    }

    public async Task AdicionarEntrevistaAsync(Entrevista entrevista)
    {
        _context.Entrevistas.Add(entrevista);
        await _context.SaveChangesAsync();
    }

    public async Task AdicionarObservacaoAsync(Observacao observacao)
    {
        _context.Observacoes.Add(observacao);
        await _context.SaveChangesAsync();
    }

    public Task SalvarAlteracoesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public async Task<RelatorioResumoDto> ObterResumoEmpresaAsync(Guid empresaId)
    {
        var vagas = await _context.Vagas
            .Where(v => v.EmpresaId == empresaId)
            .ToListAsync();

        var candidaturas = await _context.Candidaturas
            .Include(c => c.Vaga)
            .Include(c => c.AnaliseCompatibilidade)
            .Where(c => c.Vaga.EmpresaId == empresaId)
            .ToListAsync();

        var entrevistasAgendadas = await _context.Entrevistas
            .Include(e => e.Candidatura)
                .ThenInclude(c => c.Vaga)
            .CountAsync(e => e.Candidatura.Vaga.EmpresaId == empresaId && e.Status == "agendada");

        var pontuacoes = candidaturas
            .Where(c => c.AnaliseCompatibilidade != null)
            .Select(c => c.AnaliseCompatibilidade!.Pontuacao)
            .ToList();

        var funil = candidaturas
            .GroupBy(c => c.Status)
            .Select(g => new EtapaContagemDto
            {
                Status = g.Key,
                Quantidade = g.Count()
            })
            .OrderByDescending(x => x.Quantidade)
            .ToList();

        return new RelatorioResumoDto
        {
            TotalVagas = vagas.Count,
            VagasAbertas = vagas.Count(v => v.Status == "aberta"),
            TotalCandidaturas = candidaturas.Count,
            EntrevistasAgendadas = entrevistasAgendadas,
            MediaCompatibilidade = pontuacoes.Count > 0 ? Math.Round(pontuacoes.Average(), 1) : 0m,
            FunilPorEtapa = funil
        };
    }
}
