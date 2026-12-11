namespace RecruitMind.Domain.Entities;

public class AnaliseCompatibilidade
{
    public Guid AnaliseId { get; set; } = Guid.NewGuid();
    public Guid CandidaturaId { get; set; }
    public decimal Pontuacao { get; set; }
    public string Justificativa { get; set; } = string.Empty;
    public string? CriteriosJson { get; set; }
    public string? VersaoModelo { get; set; }
    public DateTime AnalisadaEm { get; set; } = DateTime.UtcNow;
    public Guid? RevisadaPorUsuarioId { get; set; }

    public Candidatura Candidatura { get; set; } = null!;
    public Usuario? RevisadaPorUsuario { get; set; }
}
