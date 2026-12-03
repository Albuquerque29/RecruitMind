using RecruitMind.Application.DTOs.Auth;
using RecruitMind.Application.Interfaces;
using RecruitMind.Application.Services;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Tests;

public class AuthServiceTests
{
    private sealed class FakeAuthRepository : IAuthRepository
    {
        public List<Usuario> Usuarios { get; } = new();

        public Task<Usuario?> ObterUsuarioPorEmailAsync(string email) =>
            Task.FromResult(Usuarios.FirstOrDefault(u => u.Email == email));

        public Task<Usuario?> ObterUsuarioPorIdAsync(Guid usuarioId) =>
            Task.FromResult(Usuarios.FirstOrDefault(u => u.UsuarioId == usuarioId));

        public Task<bool> EmailExisteAsync(string email) =>
            Task.FromResult(Usuarios.Any(u => u.Email == email));

        public Task CriarEmpresaEUsuarioAsync(Empresa empresa, Usuario usuario)
        {
            Usuarios.Add(usuario);
            return Task.CompletedTask;
        }
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string GerarHash(string senha) => $"HASH:{senha}";
        public bool Verificar(string senha, string hash) => hash == $"HASH:{senha}";
    }

    private sealed class FakeJwtGenerator : IJwtTokenGenerator
    {
        public string GerarToken(Usuario usuario) => $"TOKEN:{usuario.Email}";
    }

    [Fact]
    public async Task RegistrarAsync_DeveCriarUsuarioEToken_QuandoDadosValidos()
    {
        var repo = new FakeAuthRepository();
        var service = new AuthService(repo, new FakePasswordHasher(), new FakeJwtGenerator());

        var resp = await service.RegistrarAsync(new RegistrarRequest
        {
            NomeEmpresa = "Empresa Teste",
            NomeUsuario = "Ana",
            Email = "ana@teste.com",
            Senha = "123456"
        });

        Assert.Equal("TOKEN:ana@teste.com", resp.Token);
        Assert.Equal("administrador", resp.Usuario.Perfil);
        Assert.Single(repo.Usuarios);
    }

    [Fact]
    public async Task RegistrarAsync_DeveLancarExcecao_QuandoEmailDuplicado()
    {
        var repo = new FakeAuthRepository();
        var service = new AuthService(repo, new FakePasswordHasher(), new FakeJwtGenerator());

        await service.RegistrarAsync(new RegistrarRequest
        {
            NomeEmpresa = "Empresa A",
            NomeUsuario = "Ana",
            Email = "ana@teste.com",
            Senha = "123456"
        });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegistrarAsync(new RegistrarRequest
            {
                NomeEmpresa = "Empresa B",
                NomeUsuario = "Ana 2",
                Email = "ana@teste.com",
                Senha = "123456"
            }));
    }

    [Fact]
    public async Task LoginAsync_DeveLancarUnauthorized_QuandoSenhaIncorreta()
    {
        var repo = new FakeAuthRepository();
        var service = new AuthService(repo, new FakePasswordHasher(), new FakeJwtGenerator());

        await service.RegistrarAsync(new RegistrarRequest
        {
            NomeEmpresa = "Empresa A",
            NomeUsuario = "Ana",
            Email = "ana@teste.com",
            Senha = "123456"
        });

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.LoginAsync(new LoginRequest
            {
                Email = "ana@teste.com",
                Senha = "errada"
            }));
    }
}
