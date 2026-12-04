namespace RecruitMind.Domain.Entities;

public class Vaga
{
    public Guid VagaId { get; set; } = Guid.NewGuid();
    public Guid EmpresaId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? Localizacao { get; set; }
    public string? Modalidade { get; set; } // 'presencial' | 'remoto' | 'hibrido'
    public string Status { get; set; } = "aberta"; // 'rascunho' | 'aberta' | 'pausada' | 'encerrada'
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
    public DateTime? EncerradaEm { get; set; }

    public Empresa Empresa { get; set; } = null!;
    public ICollection<Requisito> Requisitos { get; set; } = new List<Requisito>();
    public ICollection<Candidatura> Candidaturas { get; set; } = new List<Candidatura>();
}
