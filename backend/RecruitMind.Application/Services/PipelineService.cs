using RecruitMind.Application.DTOs.Candidaturas;
using RecruitMind.Application.DTOs.Pipeline;
using RecruitMind.Application.Interfaces;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Application.Services;

public class PipelineService : IPipelineService
{
    private readonly IPipelineRepository _pipelineRepository;

    public PipelineService(IPipelineRepository pipelineRepository)
    {
        _pipelineRepository = pipelineRepository;
    }

    public async Task<CandidaturaDetalheDto?> ObterDetalheAsync(Guid candidaturaId, Guid empresaId)
    {
        var c = await _pipelineRepository.ObterDetalheCandidaturaAsync(candidaturaId, empresaId);
        if (c is null) return null;

        return new CandidaturaDetalheDto
        {
            CandidaturaId = c.CandidaturaId,
            VagaId = c.VagaId,
            TituloVaga = c.Vaga.Titulo,
            NomeCandidato = c.Candidato.Nome,
            EmailCandidato = c.Candidato.Email,
            TelefoneCandidato = c.Candidato.Telefone,
            Status = c.Status,
            NomeArquivo = c.Curriculo?.NomeArquivo,
            CriadaEm = c.CriadaEm,
            Analise = c.AnaliseCompatibilidade is null
                ? null
                : new AnaliseCompatibilidadeDto
                {
                    AnaliseId = c.AnaliseCompatibilidade.AnaliseId,
                    Pontuacao = c.AnaliseCompatibilidade.Pontuacao,
                    Justificativa = c.AnaliseCompatibilidade.Justificativa,
                    CriteriosJson = c.AnaliseCompatibilidade.CriteriosJson,
                    VersaoModelo = c.AnaliseCompatibilidade.VersaoModelo,
                    AnalisadaEm = c.AnaliseCompatibilidade.AnalisadaEm
                },
            Entrevistas = c.Entrevistas
                .OrderByDescending(e => e.DataHora)
                .Select(e => new EntrevistaDto
                {
                    EntrevistaId = e.EntrevistaId,
                    DataHora = e.DataHora,
                    Modalidade = e.Modalidade,
                    Observacoes = e.Observacoes,
                    Status = e.Status,
                    ResponsavelNome = e.Usuario?.Nome
                }).ToList(),
            HistoricoStatus = c.HistoricosStatus
                .OrderByDescending(h => h.AlteradoEm)
                .Select(h => new HistoricoStatusDto
                {
                    HistoricoId = h.HistoricoId,
                    StatusAnterior = h.StatusAnterior,
                    StatusNovo = h.StatusNovo,
                    Observacao = h.Observacao,
                    AlteradoEm = h.AlteradoEm,
                    UsuarioNome = h.Usuario?.Nome
                }).ToList(),
            Observacoes = c.Observacoes
                .OrderByDescending(o => o.CriadaEm)
                .Select(o => new ObservacaoDto
                {
                    ObservacaoId = o.ObservacaoId,
                    Texto = o.Texto,
                    CriadaEm = o.CriadaEm,
                    UsuarioNome = o.Usuario?.Nome
                }).ToList()
        };
    }

    public async Task<EntrevistaDto?> AgendarEntrevistaAsync(
        Guid candidaturaId,
        Guid empresaId,
        Guid usuarioId,
        CriarEntrevistaRequest request)
    {
        var candidatura = await _pipelineRepository.ObterDetalheCandidaturaAsync(candidaturaId, empresaId);
        if (candidatura is null) return null;

        var entrevista = new Entrevista
        {
            CandidaturaId = candidatura.CandidaturaId,
            UsuarioId = usuarioId,
            DataHora = DateTime.SpecifyKind(request.DataHora, DateTimeKind.Utc),
            Modalidade = string.IsNullOrWhiteSpace(request.Modalidade) ? "online" : request.Modalidade.Trim(),
            Observacoes = string.IsNullOrWhiteSpace(request.Observacoes) ? null : request.Observacoes.Trim(),
            Status = "agendada"
        };

        await _pipelineRepository.AdicionarEntrevistaAsync(entrevista);

        return new EntrevistaDto
        {
            EntrevistaId = entrevista.EntrevistaId,
            DataHora = entrevista.DataHora,
            Modalidade = entrevista.Modalidade,
            Observacoes = entrevista.Observacoes,
            Status = entrevista.Status
        };
    }

    public async Task<ObservacaoDto?> AdicionarObservacaoAsync(
        Guid candidaturaId,
        Guid empresaId,
        Guid usuarioId,
        CriarObservacaoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Texto))
        {
            throw new ArgumentException("O texto da observação é obrigatório.");
        }

        var candidatura = await _pipelineRepository.ObterDetalheCandidaturaAsync(candidaturaId, empresaId);
        if (candidatura is null) return null;

        var obs = new Observacao
        {
            CandidaturaId = candidatura.CandidaturaId,
            UsuarioId = usuarioId,
            Texto = request.Texto.Trim()
        };

        await _pipelineRepository.AdicionarObservacaoAsync(obs);

        return new ObservacaoDto
        {
            ObservacaoId = obs.ObservacaoId,
            Texto = obs.Texto,
            CriadaEm = obs.CriadaEm
        };
    }

    public Task<RelatorioResumoDto> ObterRelatoriosAsync(Guid empresaId)
    {
        return _pipelineRepository.ObterResumoEmpresaAsync(empresaId);
    }
}
