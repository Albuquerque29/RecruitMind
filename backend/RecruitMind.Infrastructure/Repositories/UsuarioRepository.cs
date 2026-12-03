using Microsoft.EntityFrameworkCore;
using RecruitMind.Application.Interfaces;
using RecruitMind.Domain.Entities;
using RecruitMind.Infrastructure.Persistence;

namespace RecruitMind.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly RecruitMindDbContext _context;

    public UsuarioRepository(RecruitMindDbContext context)
    {
        _context = context;
    }

    public Task<List<Usuario>> ListarPorEmpresaAsync(Guid empresaId)
    {
        return _context.Usuarios
            .Where(u => u.EmpresaId == empresaId)
            .OrderBy(u => u.Nome)
            .ToListAsync();
    }

    public Task<Usuario?> ObterPorIdAsync(Guid usuarioId, Guid empresaId)
    {
        return _context.Usuarios
            .FirstOrDefaultAsync(u => u.UsuarioId == usuarioId && u.EmpresaId == empresaId);
    }

    public Task<bool> EmailExisteAsync(string email)
    {
        return _context.Usuarios.AnyAsync(u => u.Email == email);
    }

    public async Task<Usuario> CriarAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task AtualizarAsync(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }
}
