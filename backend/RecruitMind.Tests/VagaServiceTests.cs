using RecruitMind.Application.DTOs.Vagas;
using RecruitMind.Application.Interfaces;
using RecruitMind.Application.Services;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Tests;

public class VagaServiceTests
{
    private sealed class FakeVagaRepository : IVagaRepository
    {
        public List<Vaga> Vagas { get; } = new();

        public Task<List<Vaga>> ListarPorEmpresaAsync(Guid empresaId) =>
            Task.FromResult(Vagas.Where(v => v.EmpresaId == empresaId).ToList());

        public Task<Vaga?> ObterPorIdAsync(Guid vagaId, Guid empresaId) =>
            Task.FromResult(Vagas.FirstOrDefault(v => v.VagaId == vagaId && v.EmpresaId == empresaId));

        public Task<Vaga> CriarAsync(Vaga vaga)
        {
            Vagas.Add(vaga);
            return Task.FromResult(vaga);
        }

        public Task AtualizarAsync(Vaga vaga) => Task.CompletedTask;

        public Task ExcluirAsync(Vaga vaga)
        {
            Vagas.Remove(vaga);
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task CriarAsync_DeveCriarVagaComRequisitos()
    {
        var repo = new FakeVagaRepository();
        var service = new VagaService(repo);
        var empresaId = Guid.NewGuid();

        var dto = await service.CriarAsync(empresaId, new CriarVagaRequest
        {
            Titulo = "Dev .NET",
            Descricao = "Backend C#",
            Modalidade = "remoto",
            Requisitos = new List<CriarRequisitoRequest>
            {
                new() { Descricao = "C#", Obrigatorio = true, Peso = 3 }
            }
        });

        Assert.Equal("aberta", dto.Status);
        Assert.Single(dto.Requisitos);
    }

    [Fact]
    public async Task CriarAsync_DeveRejeitarModalidadeInvalida()
    {
        var service = new VagaService(new FakeVagaRepository());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CriarAsync(Guid.NewGuid(), new CriarVagaRequest
            {
                Titulo = "Dev",
                Descricao = "Desc",
                Modalidade = "espacial"
            }));
    }

    [Fact]
    public async Task AtualizarStatusAsync_DevePreencherEncerradaEm_QuandoEncerrada()
    {
        var repo = new FakeVagaRepository();
        var service = new VagaService(repo);
        var empresaId = Guid.NewGuid();

        var criada = await service.CriarAsync(empresaId, new CriarVagaRequest
        {
            Titulo = "Dev",
            Descricao = "Desc"
        });

        var atualizada = await service.AtualizarStatusAsync(criada.VagaId, empresaId, "encerrada");

        Assert.NotNull(atualizada);
        Assert.Equal("encerrada", atualizada!.Status);
        Assert.NotNull(atualizada.EncerradaEm);
    }
}
