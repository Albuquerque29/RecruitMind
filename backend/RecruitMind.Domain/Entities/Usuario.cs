namespace RecruitMind.Domain.Entities;

public class Usuario
{
    public Guid UsuarioId { get; set; } = Guid.NewGuid();
    public Guid EmpresaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public string Perfil { get; set; } = "recrutador"; // 'recrutador' | 'administrador'
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public Empresa Empresa { get; set; } = null!;
}
