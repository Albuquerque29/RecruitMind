using RecruitMind.Application.DTOs.Vagas;
using RecruitMind.Application.Interfaces;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Application.Services;

public class VagaService : IVagaService
{
    private static readonly HashSet<string> StatusValidos = new()
    {
        "rascunho", "aberta", "pausada", "encerrada"
    };

    private static readonly HashSet<string> ModalidadesValidas = new()
    {
        "presencial", "remoto", "hibrido"
    };

    private readonly IVagaRepository _vagaRepository;

    public VagaService(IVagaRepository vagaRepository)
    {
        _vagaRepository = vagaRepository;
    }

    public async Task<List<VagaDto>> ListarPorEmpresaAsync(Guid empresaId)
    {
        var vagas = await _vagaRepository.ListarPorEmpresaAsync(empresaId);
        return vagas.Select(Mapear).ToList();
    }

    public async Task<VagaDto?> ObterPorIdAsync(Guid vagaId, Guid empresaId)
    {
        var vaga = await _vagaRepository.ObterPorIdAsync(vagaId, empresaId);
        return vaga is null ? null : Mapear(vaga);
    }

    public async Task<VagaDto> CriarAsync(Guid empresaId, CriarVagaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Titulo) || string.IsNullOrWhiteSpace(request.Descricao))
        {
            throw new ArgumentException("Título e descrição da vaga são obrigatórios.");
        }

        string? modalidade = null;
        if (!string.IsNullOrWhiteSpace(request.Modalidade))
        {
            var m = request.Modalidade.Trim().ToLowerInvariant();
            if (!ModalidadesValidas.Contains(m))
            {
                throw new ArgumentException("Modalidade inválida. Use: presencial, remoto ou hibrido.");
            }
            modalidade = m;
        }

        var vaga = new Vaga
        {
            EmpresaId = empresaId,
            Titulo = request.Titulo.Trim(),
            Descricao = request.Descricao.Trim(),
            Localizacao = string.IsNullOrWhiteSpace(request.Localizacao) ? null : request.Localizacao.Trim(),
            Modalidade = modalidade,
            Status = "aberta",
            Requisitos = request.Requisitos
                .Where(r => !string.IsNullOrWhiteSpace(r.Descricao))
                .Select(r => new Requisito
                {
                    Descricao = r.Descricao.Trim(),
                    Tipo = string.IsNullOrWhiteSpace(r.Tipo) ? "tecnico" : r.Tipo.Trim(),
                    Obrigatorio = r.Obrigatorio,
                    Peso = r.Peso > 0 ? r.Peso : 1
                })
                .ToList()
        };

        var criada = await _vagaRepository.CriarAsync(vaga);
        return Mapear(criada);
    }

    public async Task<VagaDto?> AtualizarStatusAsync(Guid vagaId, Guid empresaId, string novoStatus)
    {
        var statusNormalizado = novoStatus.Trim().ToLowerInvariant();
        if (!StatusValidos.Contains(statusNormalizado))
        {
            throw new ArgumentException("Status inválido. Use: rascunho, aberta, pausada ou encerrada.");
        }

        var vaga = await _vagaRepository.ObterPorIdAsync(vagaId, empresaId);
        if (vaga is null) return null;

        vaga.Status = statusNormalizado;
        vaga.EncerradaEm = statusNormalizado == "encerrada" ? DateTime.UtcNow : null;

        await _vagaRepository.AtualizarAsync(vaga);
        return Mapear(vaga);
    }

    public async Task<bool> ExcluirAsync(Guid vagaId, Guid empresaId)
    {
        var vaga = await _vagaRepository.ObterPorIdAsync(vagaId, empresaId);
        if (vaga is null) return false;

        await _vagaRepository.ExcluirAsync(vaga);
        return true;
    }

    private static VagaDto Mapear(Vaga v)
    {
        return new VagaDto
        {
            VagaId = v.VagaId,
            EmpresaId = v.EmpresaId,
            Titulo = v.Titulo,
            Descricao = v.Descricao,
            Localizacao = v.Localizacao,
            Modalidade = v.Modalidade,
            Status = v.Status,
            CriadaEm = v.CriadaEm,
            EncerradaEm = v.EncerradaEm,
            Requisitos = v.Requisitos.Select(r => new RequisitoDto
            {
                RequisitoId = r.RequisitoId,
                Descricao = r.Descricao,
                Tipo = r.Tipo,
                Obrigatorio = r.Obrigatorio,
                Peso = r.Peso
            }).ToList()
        };
    }
}
