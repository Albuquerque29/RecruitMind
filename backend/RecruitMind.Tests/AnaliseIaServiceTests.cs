using Microsoft.Extensions.Configuration;
using RecruitMind.Domain.Entities;
using RecruitMind.Infrastructure.Services;

namespace RecruitMind.Tests;

public class AnaliseIaServiceTests
{
    private static AnaliseIaService CriarServiceSemChave()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();
        return new AnaliseIaService(config);
    }

    [Fact]
    public async Task AnalisarAsync_DeveRetornar100_QuandoTodosRequisitosEstaoNoCurriculo()
    {
        var service = CriarServiceSemChave();
        var vaga = new Vaga
        {
            Titulo = "Dev Backend",
            Descricao = "API REST",
            Requisitos = new List<Requisito>
            {
                new() { Descricao = "C#", Peso = 2, Obrigatorio = true },
                new() { Descricao = "PostgreSQL", Peso = 1, Obrigatorio = false }
            }
        };

        var resultado = await service.AnalisarAsync(vaga, "Experiência com C# e banco PostgreSQL.");

        Assert.Equal(100m, resultado.Pontuacao);
        Assert.Equal("local-heuristico-v1", resultado.VersaoModelo);
    }

    [Fact]
    public async Task AnalisarAsync_DeveCalcularPontuacaoParcialPonderada()
    {
        var service = CriarServiceSemChave();
        var vaga = new Vaga
        {
            Titulo = "Dev Fullstack",
            Descricao = "Web",
            Requisitos = new List<Requisito>
            {
                new() { Descricao = "React", Peso = 3, Obrigatorio = true },
                new() { Descricao = "Docker", Peso = 1, Obrigatorio = false }
            }
        };

        var resultado = await service.AnalisarAsync(vaga, "Desenvolvedor React e TypeScript.");

        Assert.Equal(75m, resultado.Pontuacao);
    }
}
