using RecruitMind.Application.DTOs.Candidaturas;
using RecruitMind.Application.DTOs.Pipeline;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Application.Interfaces;

public interface IPipelineRepository
{
    Task<Candidatura?> ObterDetalheCandidaturaAsync(Guid candidaturaId, Guid empresaId);
    Task<Entrevista?> ObterEntrevistaAsync(Guid entrevistaId, Guid empresaId);
    Task AdicionarEntrevistaAsync(Entrevista entrevista);
    Task AdicionarObservacaoAsync(Observacao observacao);
    Task SalvarAlteracoesAsync();
    Task<RelatorioResumoDto> ObterResumoEmpresaAsync(Guid empresaId);
}

public interface IPipelineService
{
    Task<CandidaturaDetalheDto?> ObterDetalheAsync(Guid candidaturaId, Guid empresaId);
    Task<EntrevistaDto?> AgendarEntrevistaAsync(Guid candidaturaId, Guid empresaId, Guid usuarioId, CriarEntrevistaRequest request);
    Task<EntrevistaDto?> AtualizarStatusEntrevistaAsync(Guid entrevistaId, Guid empresaId, string status);
    Task<ObservacaoDto?> AdicionarObservacaoAsync(Guid candidaturaId, Guid empresaId, Guid usuarioId, CriarObservacaoRequest request);
    Task<AnaliseCompatibilidadeDto?> RevisarAnaliseAsync(Guid candidaturaId, Guid empresaId, Guid usuarioId, RevisarAnaliseRequest request);
    Task<RelatorioResumoDto> ObterRelatoriosAsync(Guid empresaId);
}
