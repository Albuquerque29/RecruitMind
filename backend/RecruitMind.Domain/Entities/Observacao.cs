namespace RecruitMind.Domain.Entities;

public class Observacao
{
    public Guid ObservacaoId { get; set; } = Guid.NewGuid();
    public Guid CandidaturaId { get; set; }
    public Guid? UsuarioId { get; set; }
    public string Texto { get; set; } = string.Empty;
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;

    public Candidatura Candidatura { get; set; } = null!;
    public Usuario? Usuario { get; set; }
}
