namespace RecruitMind.Domain.Entities;

public class Empresa
{
    public Guid EmpresaId { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public string? Cnpj { get; set; }
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;

    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    public ICollection<Vaga> Vagas { get; set; } = new List<Vaga>();
}
