using RecruitMind.Application.DTOs.Auth;
using RecruitMind.Application.Interfaces;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Application.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IAuthRepository authRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _authRepository = authRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse> RegistrarAsync(RegistrarRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NomeEmpresa) ||
            string.IsNullOrWhiteSpace(request.NomeUsuario) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Senha))
        {
            throw new ArgumentException("Preencha todos os campos obrigatórios.");
        }

        if (request.Senha.Length < 6)
        {
            throw new ArgumentException("A senha deve ter pelo menos 6 caracteres.");
        }

        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        if (await _authRepository.EmailExisteAsync(emailNormalizado))
        {
            throw new InvalidOperationException("Já existe um usuário cadastrado com este e-mail.");
        }

        var empresa = new Empresa
        {
            Nome = request.NomeEmpresa.Trim(),
            Cnpj = string.IsNullOrWhiteSpace(request.CnpjEmpresa) ? null : request.CnpjEmpresa.Trim(),
            Email = emailNormalizado
        };

        var usuario = new Usuario
        {
            EmpresaId = empresa.EmpresaId,
            Nome = request.NomeUsuario.Trim(),
            Email = emailNormalizado,
            SenhaHash = _passwordHasher.GerarHash(request.Senha),
            Perfil = "administrador",
            Ativo = true,
            Empresa = empresa
        };

        await _authRepository.CriarEmpresaEUsuarioAsync(empresa, usuario);

        return GerarResposta(usuario);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var usuario = await _authRepository.ObterUsuarioPorEmailAsync(emailNormalizado);

        if (usuario is null || !usuario.Ativo || !_passwordHasher.Verificar(request.Senha, usuario.SenhaHash))
        {
            throw new UnauthorizedAccessException("E-mail ou senha inválidos.");
        }

        return GerarResposta(usuario);
    }

    public async Task<UsuarioLogadoDto?> ObterPorIdAsync(Guid usuarioId)
    {
        var usuario = await _authRepository.ObterUsuarioPorIdAsync(usuarioId);
        if (usuario is null) return null;

        return MapearUsuario(usuario);
    }

    private AuthResponse GerarResposta(Usuario usuario)
    {
        return new AuthResponse
        {
            Token = _jwtTokenGenerator.GerarToken(usuario),
            Usuario = MapearUsuario(usuario)
        };
    }

    private static UsuarioLogadoDto MapearUsuario(Usuario usuario)
    {
        return new UsuarioLogadoDto
        {
            UsuarioId = usuario.UsuarioId,
            EmpresaId = usuario.EmpresaId,
            NomeEmpresa = usuario.Empresa?.Nome ?? string.Empty,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Perfil = usuario.Perfil
        };
    }
}
