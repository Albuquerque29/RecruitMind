namespace RecruitMind.Application.DTOs.Auth;

public class RegistrarRequest
{
    public string NomeEmpresa { get; set; } = string.Empty;
    public string? CnpjEmpresa { get; set; }
    public string NomeUsuario { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}

public class UsuarioLogadoDto
{
    public Guid UsuarioId { get; set; }
    public Guid EmpresaId { get; set; }
    public string NomeEmpresa { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
}

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public UsuarioLogadoDto Usuario { get; set; } = null!;
}
