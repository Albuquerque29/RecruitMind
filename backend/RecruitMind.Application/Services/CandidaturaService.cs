using RecruitMind.Application.DTOs.Candidaturas;
using RecruitMind.Application.Interfaces;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Application.Services;

public class CandidaturaService : ICandidaturaService
{
    private static readonly HashSet<string> ExtensoesPermitidas = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".docx"
    };

    private static readonly HashSet<string> StatusValidos = new()
    {
        "recebido", "em_analise", "selecionado", "entrevista", "aprovado", "rejeitado"
    };

    private readonly ICandidaturaRepository _candidaturaRepository;
    private readonly IVagaRepository _vagaRepository;
    private readonly IArquivoStorage _arquivoStorage;
    private readonly IFilaProcessamento _filaProcessamento;

    public CandidaturaService(
        ICandidaturaRepository candidaturaRepository,
        IVagaRepository vagaRepository,
        IArquivoStorage arquivoStorage,
        IFilaProcessamento filaProcessamento)
    {
        _candidaturaRepository = candidaturaRepository;
        _vagaRepository = vagaRepository;
        _arquivoStorage = arquivoStorage;
        _filaProcessamento = filaProcessamento;
    }

    public async Task<List<CandidaturaDto>> ListarAsync(Guid empresaId, Guid? vagaId = null)
    {
        var lista = await _candidaturaRepository.ListarPorEmpresaAsync(empresaId, vagaId);
        return lista.Select(Mapear).ToList();
    }

    public async Task<CandidaturaDto> EnviarCandidaturaAsync(
        Guid empresaId,
        Guid vagaId,
        string nome,
        string? email,
        string? telefone,
        Stream arquivoStream,
        string nomeArquivo,
        string tipoMime)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do candidato é obrigatório.");
        }

        var extensao = Path.GetExtension(nomeArquivo);
        if (!ExtensoesPermitidas.Contains(extensao))
        {
            throw new ArgumentException("Formato inválido. Envie apenas arquivos PDF ou DOCX.");
        }

        var vaga = await _vagaRepository.ObterPorIdAsync(vagaId, empresaId)
            ?? throw new KeyNotFoundException("Vaga não encontrada para esta empresa.");

        var emailNormalizado = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
        if (emailNormalizado is not null && await _candidaturaRepository.CandidatoJaInscritoAsync(vaga.VagaId, emailNormalizado))
        {
            throw new InvalidOperationException("Este candidato já possui candidatura para esta vaga.");
        }

        var caminhoPrivado = await _arquivoStorage.SalvarAsync(arquivoStream, nomeArquivo);

        var candidato = new Candidato
        {
            Nome = nome.Trim(),
            Email = emailNormalizado,
            Telefone = string.IsNullOrWhiteSpace(telefone) ? null : telefone.Trim()
        };

        var curriculo = new Curriculo
        {
            CandidatoId = candidato.CandidatoId,
            NomeArquivo = nomeArquivo,
            TipoMime = tipoMime,
            CaminhoPrivado = caminhoPrivado,
            StatusProcessamento = "pendente"
        };

        var candidatura = new Candidatura
        {
            VagaId = vaga.VagaId,
            CandidatoId = candidato.CandidatoId,
            CurriculoId = curriculo.CurriculoId,
            Status = "recebido",
            Vaga = vaga,
            Candidato = candidato,
            Curriculo = curriculo
        };

        await _candidaturaRepository.CriarComCurriculoAsync(candidato, curriculo, candidatura);
        await _filaProcessamento.EnfileirarAsync(candidatura.CandidaturaId);

        return Mapear(candidatura);
    }

    public async Task<CandidaturaDto?> AtualizarStatusAsync(
        Guid candidaturaId,
        Guid empresaId,
        Guid usuarioId,
        AtualizarStatusCandidaturaRequest request)
    {
        var novoStatus = request.Status.Trim().ToLowerInvariant();
        if (!StatusValidos.Contains(novoStatus))
        {
            throw new ArgumentException("Status inválido.");
        }

        var candidatura = await _candidaturaRepository.ObterPorIdAsync(candidaturaId, empresaId);
        if (candidatura is null) return null;

        var anterior = candidatura.Status;
        candidatura.Status = novoStatus;
        candidatura.AtualizadaEm = DateTime.UtcNow;

        candidatura.HistoricosStatus.Add(new HistoricoStatus
        {
            CandidaturaId = candidatura.CandidaturaId,
            UsuarioId = usuarioId,
            StatusAnterior = anterior,
            StatusNovo = novoStatus,
            Observacao = string.IsNullOrWhiteSpace(request.Observacao) ? null : request.Observacao.Trim()
        });

        await _candidaturaRepository.SalvarAlteracoesAsync();
        return Mapear(candidatura);
    }

    public async Task<bool> ReprocessarAsync(Guid candidaturaId, Guid empresaId)
    {
        var candidatura = await _candidaturaRepository.ObterPorIdAsync(candidaturaId, empresaId);
        if (candidatura?.Curriculo is null) return false;

        candidatura.Curriculo.StatusProcessamento = "pendente";
        await _candidaturaRepository.SalvarAlteracoesAsync();
        await _filaProcessamento.EnfileirarAsync(candidatura.CandidaturaId);
        return true;
    }

    private static CandidaturaDto Mapear(Candidatura c)
    {
        return new CandidaturaDto
        {
            CandidaturaId = c.CandidaturaId,
            VagaId = c.VagaId,
            TituloVaga = c.Vaga?.Titulo ?? string.Empty,
            CandidatoId = c.CandidatoId,
            NomeCandidato = c.Candidato?.Nome ?? string.Empty,
            EmailCandidato = c.Candidato?.Email,
            TelefoneCandidato = c.Candidato?.Telefone,
            Status = c.Status,
            StatusProcessamentoCurriculo = c.Curriculo?.StatusProcessamento ?? "pendente",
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
                }
        };
    }
}
