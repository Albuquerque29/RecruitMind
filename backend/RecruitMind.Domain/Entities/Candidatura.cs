namespace RecruitMind.Domain.Entities;

public class Candidatura
{
    public Guid CandidaturaId { get; set; } = Guid.NewGuid();
    public Guid VagaId { get; set; }
    public Guid CandidatoId { get; set; }
    public Guid? CurriculoId { get; set; }
    public string Status { get; set; } = "recebido"; // 'recebido' | 'em_analise' | 'selecionado' | 'entrevista' | 'aprovado' | 'rejeitado'
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
    public DateTime AtualizadaEm { get; set; } = DateTime.UtcNow;

    public Vaga Vaga { get; set; } = null!;
    public Candidato Candidato { get; set; } = null!;
    public Curriculo? Curriculo { get; set; }
    public AnaliseCompatibilidade? AnaliseCompatibilidade { get; set; }
    public ICollection<Entrevista> Entrevistas { get; set; } = new List<Entrevista>();
    public ICollection<HistoricoStatus> HistoricosStatus { get; set; } = new List<HistoricoStatus>();
    public ICollection<Observacao> Observacoes { get; set; } = new List<Observacao>();
}
