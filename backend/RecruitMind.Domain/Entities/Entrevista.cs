namespace RecruitMind.Domain.Entities;

public class Entrevista
{
    public Guid EntrevistaId { get; set; } = Guid.NewGuid();
    public Guid CandidaturaId { get; set; }
    public Guid? UsuarioId { get; set; }
    public DateTime DataHora { get; set; }
    public string? Modalidade { get; set; }
    public string? Observacoes { get; set; }
    public string Status { get; set; } = "agendada"; // 'agendada' | 'realizada' | 'cancelada'

    public Candidatura Candidatura { get; set; } = null!;
    public Usuario? Usuario { get; set; }
}
