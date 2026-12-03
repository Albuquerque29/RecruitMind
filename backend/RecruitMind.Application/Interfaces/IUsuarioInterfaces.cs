using RecruitMind.Application.DTOs.Usuarios;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<List<Usuario>> ListarPorEmpresaAsync(Guid empresaId);
    Task<Usuario?> ObterPorIdAsync(Guid usuarioId, Guid empresaId);
    Task<bool> EmailExisteAsync(string email);
    Task<Usuario> CriarAsync(Usuario usuario);
    Task AtualizarAsync(Usuario usuario);
}

public interface IUsuarioService
{
    Task<List<UsuarioEmpresaDto>> ListarPorEmpresaAsync(Guid empresaId);
    Task<UsuarioEmpresaDto> CriarAsync(Guid empresaId, CriarUsuarioEmpresaRequest request);
    Task<UsuarioEmpresaDto?> AtualizarAtivoAsync(Guid usuarioId, Guid empresaId, bool ativo);
}
