using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RecruitMind.Application.Interfaces;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Infrastructure.Services;

public class ProcessamentoCurriculoWorker : BackgroundService
{
    private readonly IFilaProcessamento _fila;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ProcessamentoCurriculoWorker> _logger;

    public ProcessamentoCurriculoWorker(
        IFilaProcessamento fila,
        IServiceScopeFactory scopeFactory,
        ILogger<ProcessamentoCurriculoWorker> logger)
    {
        _fila = fila;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            Guid candidaturaId;
            try
            {
                candidaturaId = await _fila.DesenfileirarAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }

            await ProcessarCandidaturaAsync(candidaturaId);
        }
    }

    private async Task ProcessarCandidaturaAsync(Guid candidaturaId)
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<ICandidaturaRepository>();
        var storage = scope.ServiceProvider.GetRequiredService<IArquivoStorage>();
        var extrator = scope.ServiceProvider.GetRequiredService<IExtratorTextoService>();
        var ia = scope.ServiceProvider.GetRequiredService<IAnaliseIaService>();

        var candidatura = await repo.ObterParaProcessamentoAsync(candidaturaId);
        if (candidatura?.Curriculo is null) return;

        try
        {
            candidatura.Curriculo.StatusProcessamento = "processando";
            await repo.SalvarAlteracoesAsync();

            await using var stream = await storage.AbrirLeituraAsync(candidatura.Curriculo.CaminhoPrivado);
            var texto = await extrator.ExtrairTextoAsync(
                stream,
                candidatura.Curriculo.TipoMime,
                candidatura.Curriculo.NomeArquivo);

            candidatura.Curriculo.TextoExtraido = texto;
            candidatura.Curriculo.StatusProcessamento = "concluido";

            var resultado = await ia.AnalisarAsync(candidatura.Vaga, texto);

            var analise = new AnaliseCompatibilidade
            {
                CandidaturaId = candidatura.CandidaturaId,
                Pontuacao = resultado.Pontuacao,
                Justificativa = resultado.Justificativa,
                CriteriosJson = resultado.CriteriosJson,
                VersaoModelo = resultado.VersaoModelo
            };

            await repo.AdicionarAnaliseAsync(analise);

            candidatura.Status = "em_analise";
            candidatura.AtualizadaEm = DateTime.UtcNow;

            await repo.SalvarAlteracoesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar currículo da candidatura {CandidaturaId}", candidaturaId);
            try
            {
                candidatura.Curriculo.StatusProcessamento = "erro";
                await repo.SalvarAlteracoesAsync();
            }
            catch
            {
                // evita derrubar o worker em caso de erro secundário
            }
        }
    }
}
