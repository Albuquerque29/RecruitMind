using RecruitMind.Application.DTOs.Candidaturas;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Application.Interfaces;

public interface IArquivoStorage
{
    Task<string> SalvarAsync(Stream conteudo, string nomeArquivoOriginal);
    Task<Stream> AbrirLeituraAsync(string caminhoPrivado);
}

public interface IExtratorTextoService
{
    Task<string> ExtrairTextoAsync(Stream arquivo, string tipoMime, string nomeArquivo);
}

public interface IAnaliseIaService
{
    Task<ResultadoAnaliseIa> AnalisarAsync(Vaga vaga, string textoCurriculo);
}

public interface IFilaProcessamento
{
    ValueTask EnfileirarAsync(Guid candidaturaId);
    ValueTask<Guid> DesenfileirarAsync(CancellationToken cancellationToken);
}

public interface ICandidaturaRepository
{
    Task<List<Candidatura>> ListarPorEmpresaAsync(Guid empresaId, Guid? vagaId = null);
    Task<Candidatura?> ObterPorIdAsync(Guid candidaturaId, Guid empresaId);
    Task<Candidatura?> ObterParaProcessamentoAsync(Guid candidaturaId);
    Task<bool> CandidatoJaInscritoAsync(Guid vagaId, string email);
    Task<Candidatura> CriarComCurriculoAsync(Candidato candidato, Curriculo curriculo, Candidatura candidatura);
    Task AdicionarAnaliseAsync(AnaliseCompatibilidade analise);
    Task SalvarAlteracoesAsync();
}

public interface ICandidaturaService
{
    Task<List<CandidaturaDto>> ListarAsync(Guid empresaId, Guid? vagaId = null);
    Task<CandidaturaDto> EnviarCandidaturaAsync(
        Guid empresaId,
        Guid vagaId,
        string nome,
        string? email,
        string? telefone,
        Stream arquivoStream,
        string nomeArquivo,
        string tipoMime);
    Task<CandidaturaDto?> AtualizarStatusAsync(Guid candidaturaId, Guid empresaId, Guid usuarioId, AtualizarStatusCandidaturaRequest request);
    Task<bool> ReprocessarAsync(Guid candidaturaId, Guid empresaId);
}
