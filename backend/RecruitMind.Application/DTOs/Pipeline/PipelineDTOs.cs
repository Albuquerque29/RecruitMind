using RecruitMind.Application.DTOs.Candidaturas;

namespace RecruitMind.Application.DTOs.Pipeline;

public class EntrevistaDto
{
    public Guid EntrevistaId { get; set; }
    public DateTime DataHora { get; set; }
    public string? Modalidade { get; set; }
    public string? Observacoes { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ResponsavelNome { get; set; }
}

public class HistoricoStatusDto
{
    public Guid HistoricoId { get; set; }
    public string? StatusAnterior { get; set; }
    public string StatusNovo { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public DateTime AlteradoEm { get; set; }
    public string? UsuarioNome { get; set; }
}

public class ObservacaoDto
{
    public Guid ObservacaoId { get; set; }
    public string Texto { get; set; } = string.Empty;
    public DateTime CriadaEm { get; set; }
    public string? UsuarioNome { get; set; }
}

public class CandidaturaDetalheDto
{
    public Guid CandidaturaId { get; set; }
    public Guid VagaId { get; set; }
    public string TituloVaga { get; set; } = string.Empty;
    public string NomeCandidato { get; set; } = string.Empty;
    public string? EmailCandidato { get; set; }
    public string? TelefoneCandidato { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? NomeArquivo { get; set; }
    public DateTime CriadaEm { get; set; }
    public AnaliseCompatibilidadeDto? Analise { get; set; }
    public List<EntrevistaDto> Entrevistas { get; set; } = new();
    public List<HistoricoStatusDto> HistoricoStatus { get; set; } = new();
    public List<ObservacaoDto> Observacoes { get; set; } = new();
}

public class CriarEntrevistaRequest
{
    public DateTime DataHora { get; set; }
    public string? Modalidade { get; set; }
    public string? Observacoes { get; set; }
}

public class CriarObservacaoRequest
{
    public string Texto { get; set; } = string.Empty;
}

public class AtualizarStatusEntrevistaRequest
{
    public string Status { get; set; } = string.Empty;
}

public class RevisarAnaliseRequest
{
    public decimal Pontuacao { get; set; }
    public string Justificativa { get; set; } = string.Empty;
}

public class EtapaContagemDto
{
    public string Status { get; set; } = string.Empty;
    public int Quantidade { get; set; }
}

public class RelatorioResumoDto
{
    public int TotalVagas { get; set; }
    public int VagasAbertas { get; set; }
    public int TotalCandidaturas { get; set; }
    public int EntrevistasAgendadas { get; set; }
    public decimal MediaCompatibilidade { get; set; }
    public List<EtapaContagemDto> FunilPorEtapa { get; set; } = new();
}
