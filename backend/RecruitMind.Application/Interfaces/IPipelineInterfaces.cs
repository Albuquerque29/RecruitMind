using RecruitMind.Application.DTOs.Pipeline;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Application.Interfaces;

public interface IPipelineRepository
{
    Task<Candidatura?> ObterDetalheCandidaturaAsync(Guid candidaturaId, Guid empresaId);
    Task AdicionarEntrevistaAsync(Entrevista entrevista);
    Task AdicionarObservacaoAsync(Observacao observacao);
    Task<RelatorioResumoDto> ObterResumoEmpresaAsync(Guid empresaId);
}

public interface IPipelineService
{
    Task<CandidaturaDetalheDto?> ObterDetalheAsync(Guid candidaturaId, Guid empresaId);
    Task<EntrevistaDto?> AgendarEntrevistaAsync(Guid candidaturaId, Guid empresaId, Guid usuarioId, CriarEntrevistaRequest request);
    Task<ObservacaoDto?> AdicionarObservacaoAsync(Guid candidaturaId, Guid empresaId, Guid usuarioId, CriarObservacaoRequest request);
    Task<RelatorioResumoDto> ObterRelatoriosAsync(Guid empresaId);
}
