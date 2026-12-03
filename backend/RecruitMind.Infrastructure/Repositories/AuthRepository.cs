using Microsoft.EntityFrameworkCore;
using RecruitMind.Application.Interfaces;
using RecruitMind.Domain.Entities;
using RecruitMind.Infrastructure.Persistence;

namespace RecruitMind.Infrastructure.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly RecruitMindDbContext _context;

    public AuthRepository(RecruitMindDbContext context)
    {
        _context = context;
    }

    public Task<Usuario?> ObterUsuarioPorEmailAsync(string email)
    {
        return _context.Usuarios
            .Include(u => u.Empresa)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public Task<Usuario?> ObterUsuarioPorIdAsync(Guid usuarioId)
    {
        return _context.Usuarios
            .Include(u => u.Empresa)
            .FirstOrDefaultAsync(u => u.UsuarioId == usuarioId);
    }

    public Task<bool> EmailExisteAsync(string email)
    {
        return _context.Usuarios.AnyAsync(u => u.Email == email);
    }

    public async Task CriarEmpresaEUsuarioAsync(Empresa empresa, Usuario usuario)
    {
        _context.Empresas.Add(empresa);
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
    }
}
