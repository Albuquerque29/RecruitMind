namespace RecruitMind.Application.DTOs.Candidaturas;

public class AnaliseCompatibilidadeDto
{
    public Guid AnaliseId { get; set; }
    public decimal Pontuacao { get; set; }
    public string Justificativa { get; set; } = string.Empty;
    public string? CriteriosJson { get; set; }
    public string? VersaoModelo { get; set; }
    public DateTime AnalisadaEm { get; set; }
}

public class CandidaturaDto
{
    public Guid CandidaturaId { get; set; }
    public Guid VagaId { get; set; }
    public string TituloVaga { get; set; } = string.Empty;
    public Guid CandidatoId { get; set; }
    public string NomeCandidato { get; set; } = string.Empty;
    public string? EmailCandidato { get; set; }
    public string? TelefoneCandidato { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusProcessamentoCurriculo { get; set; } = "pendente";
    public string? NomeArquivo { get; set; }
    public DateTime CriadaEm { get; set; }
    public AnaliseCompatibilidadeDto? Analise { get; set; }
}

public class ResultadoAnaliseIa
{
    public decimal Pontuacao { get; set; }
    public string Justificativa { get; set; } = string.Empty;
    public string CriteriosJson { get; set; } = "{}";
    public string VersaoModelo { get; set; } = string.Empty;
}

public class AtualizarStatusCandidaturaRequest
{
    public string Status { get; set; } = string.Empty;
    public string? Observacao { get; set; }
}
