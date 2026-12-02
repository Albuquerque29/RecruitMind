namespace RecruitMind.Domain.Entities;

public class HistoricoStatus
{
    public Guid HistoricoId { get; set; } = Guid.NewGuid();
    public Guid CandidaturaId { get; set; }
    public Guid? UsuarioId { get; set; }
    public string? StatusAnterior { get; set; }
    public string StatusNovo { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public DateTime AlteradoEm { get; set; } = DateTime.UtcNow;

    public Candidatura Candidatura { get; set; } = null!;
    public Usuario? Usuario { get; set; }
}
