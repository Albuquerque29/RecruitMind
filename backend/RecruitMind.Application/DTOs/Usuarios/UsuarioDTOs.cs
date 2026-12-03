namespace RecruitMind.Application.DTOs.Usuarios;

public class UsuarioEmpresaDto
{
    public Guid UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public DateTime CriadoEm { get; set; }
}

public class CriarUsuarioEmpresaRequest
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public string Perfil { get; set; } = "recrutador";
}

public class AtualizarAtivoUsuarioRequest
{
    public bool Ativo { get; set; }
}
