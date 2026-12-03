using RecruitMind.Application.DTOs.Usuarios;
using RecruitMind.Application.Interfaces;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;

    public UsuarioService(IUsuarioRepository usuarioRepository, IPasswordHasher passwordHasher)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<List<UsuarioEmpresaDto>> ListarPorEmpresaAsync(Guid empresaId)
    {
        var usuarios = await _usuarioRepository.ListarPorEmpresaAsync(empresaId);
        return usuarios.Select(Mapear).ToList();
    }

    public async Task<UsuarioEmpresaDto> CriarAsync(Guid empresaId, CriarUsuarioEmpresaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Senha))
        {
            throw new ArgumentException("Nome, e-mail e senha são obrigatórios.");
        }

        if (request.Senha.Length < 6)
        {
            throw new ArgumentException("A senha deve ter pelo menos 6 caracteres.");
        }

        var perfil = request.Perfil.Trim().ToLowerInvariant();
        if (perfil is not ("recrutador" or "administrador"))
        {
            throw new ArgumentException("Perfil inválido. Use 'recrutador' ou 'administrador'.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _usuarioRepository.EmailExisteAsync(email))
        {
            throw new InvalidOperationException("Já existe um usuário com este e-mail.");
        }

        var usuario = new Usuario
        {
            EmpresaId = empresaId,
            Nome = request.Nome.Trim(),
            Email = email,
            SenhaHash = _passwordHasher.GerarHash(request.Senha),
            Perfil = perfil,
            Ativo = true
        };

        var criado = await _usuarioRepository.CriarAsync(usuario);
        return Mapear(criado);
    }

    public async Task<UsuarioEmpresaDto?> AtualizarAtivoAsync(Guid usuarioId, Guid empresaId, bool ativo)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, empresaId);
        if (usuario is null) return null;

        usuario.Ativo = ativo;
        await _usuarioRepository.AtualizarAsync(usuario);
        return Mapear(usuario);
    }

    private static UsuarioEmpresaDto Mapear(Usuario u) => new()
    {
        UsuarioId = u.UsuarioId,
        Nome = u.Nome,
        Email = u.Email,
        Perfil = u.Perfil,
        Ativo = u.Ativo,
        CriadoEm = u.CriadoEm
    };
}
