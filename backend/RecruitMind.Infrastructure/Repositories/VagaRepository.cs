using Microsoft.EntityFrameworkCore;
using RecruitMind.Application.Interfaces;
using RecruitMind.Domain.Entities;
using RecruitMind.Infrastructure.Persistence;

namespace RecruitMind.Infrastructure.Repositories;

public class VagaRepository : IVagaRepository
{
    private readonly RecruitMindDbContext _context;

    public VagaRepository(RecruitMindDbContext context)
    {
        _context = context;
    }

    public Task<List<Vaga>> ListarPorEmpresaAsync(Guid empresaId)
    {
        return _context.Vagas
            .Include(v => v.Requisitos)
            .Where(v => v.EmpresaId == empresaId)
            .OrderByDescending(v => v.CriadaEm)
            .ToListAsync();
    }

    public Task<Vaga?> ObterPorIdAsync(Guid vagaId, Guid empresaId)
    {
        return _context.Vagas
            .Include(v => v.Requisitos)
            .FirstOrDefaultAsync(v => v.VagaId == vagaId && v.EmpresaId == empresaId);
    }

    public async Task<Vaga> CriarAsync(Vaga vaga)
    {
        _context.Vagas.Add(vaga);
        await _context.SaveChangesAsync();
        return vaga;
    }

    public async Task AtualizarAsync(Vaga vaga)
    {
        _context.Vagas.Update(vaga);
        await _context.SaveChangesAsync();
    }

    public async Task ExcluirAsync(Vaga vaga)
    {
        _context.Vagas.Remove(vaga);
        await _context.SaveChangesAsync();
    }
}
