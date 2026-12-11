namespace RecruitMind.Domain.Entities;

public class Candidato
{
    public Guid CandidatoId { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public ICollection<Curriculo> Curriculos { get; set; } = new List<Curriculo>();
    public ICollection<Candidatura> Candidaturas { get; set; } = new List<Candidatura>();
}
