using Microsoft.EntityFrameworkCore;
using RecruitMind.Application.Interfaces;
using RecruitMind.Domain.Entities;
using RecruitMind.Infrastructure.Persistence;

namespace RecruitMind.Infrastructure.Repositories;

public class CandidaturaRepository : ICandidaturaRepository
{
    private readonly RecruitMindDbContext _context;

    public CandidaturaRepository(RecruitMindDbContext context)
    {
        _context = context;
    }

    public Task<List<Candidatura>> ListarPorEmpresaAsync(Guid empresaId, Guid? vagaId = null)
    {
        var query = _context.Candidaturas
            .Include(c => c.Vaga)
            .Include(c => c.Candidato)
            .Include(c => c.Curriculo)
            .Include(c => c.AnaliseCompatibilidade)
            .Where(c => c.Vaga.EmpresaId == empresaId);

        if (vagaId.HasValue)
        {
            query = query.Where(c => c.VagaId == vagaId.Value);
        }

        return query
            .OrderByDescending(c => c.AnaliseCompatibilidade != null ? c.AnaliseCompatibilidade.Pontuacao : -1m)
            .ThenByDescending(c => c.CriadaEm)
            .ToListAsync();
    }

    public Task<Candidatura?> ObterPorIdAsync(Guid candidaturaId, Guid empresaId)
    {
        return _context.Candidaturas
            .Include(c => c.Vaga)
            .Include(c => c.Candidato)
            .Include(c => c.Curriculo)
            .Include(c => c.AnaliseCompatibilidade)
            .FirstOrDefaultAsync(c => c.CandidaturaId == candidaturaId && c.Vaga.EmpresaId == empresaId);
    }

    public Task<Candidatura?> ObterParaProcessamentoAsync(Guid candidaturaId)
    {
        return _context.Candidaturas
            .Include(c => c.Vaga)
                .ThenInclude(v => v.Requisitos)
            .Include(c => c.Curriculo)
            .Include(c => c.AnaliseCompatibilidade)
            .FirstOrDefaultAsync(c => c.CandidaturaId == candidaturaId);
    }

    public Task<bool> CandidatoJaInscritoAsync(Guid vagaId, string email)
    {
        return _context.Candidaturas
            .Include(c => c.Candidato)
            .AnyAsync(c => c.VagaId == vagaId && c.Candidato.Email == email);
    }

    public async Task<Candidatura> CriarComCurriculoAsync(
        Candidato candidato,
        Curriculo curriculo,
        Candidatura candidatura)
    {
        _context.Candidatos.Add(candidato);
        _context.Curriculos.Add(curriculo);
        _context.Candidaturas.Add(candidatura);
        await _context.SaveChangesAsync();
        return candidatura;
    }

    public Task AdicionarAnaliseAsync(AnaliseCompatibilidade analise)
    {
        _context.AnalisesCompatibilidade.Add(analise);
        return Task.CompletedTask;
    }

    public Task SalvarAlteracoesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
