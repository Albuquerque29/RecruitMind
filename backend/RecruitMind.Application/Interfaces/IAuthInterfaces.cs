using RecruitMind.Application.DTOs.Auth;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegistrarAsync(RegistrarRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<UsuarioLogadoDto?> ObterPorIdAsync(Guid usuarioId);
}

public interface IAuthRepository
{
    Task<Usuario?> ObterUsuarioPorEmailAsync(string email);
    Task<Usuario?> ObterUsuarioPorIdAsync(Guid usuarioId);
    Task<bool> EmailExisteAsync(string email);
    Task CriarEmpresaEUsuarioAsync(Empresa empresa, Usuario usuario);
}

public interface IPasswordHasher
{
    string GerarHash(string senha);
    bool Verificar(string senha, string hash);
}

public interface IJwtTokenGenerator
{
    string GerarToken(Usuario usuario);
}
