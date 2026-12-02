using RecruitMind.Application.DTOs.Vagas;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Application.Interfaces;

public interface IVagaService
{
    Task<List<VagaDto>> ListarPorEmpresaAsync(Guid empresaId);
    Task<VagaDto?> ObterPorIdAsync(Guid vagaId, Guid empresaId);
    Task<VagaDto> CriarAsync(Guid empresaId, CriarVagaRequest request);
    Task<VagaDto?> AtualizarStatusAsync(Guid vagaId, Guid empresaId, string novoStatus);
    Task<bool> ExcluirAsync(Guid vagaId, Guid empresaId);
}

public interface IVagaRepository
{
    Task<List<Vaga>> ListarPorEmpresaAsync(Guid empresaId);
    Task<Vaga?> ObterPorIdAsync(Guid vagaId, Guid empresaId);
    Task<Vaga> CriarAsync(Vaga vaga);
    Task AtualizarAsync(Vaga vaga);
    Task ExcluirAsync(Vaga vaga);
}
