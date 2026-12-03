using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using RecruitMind.Application.DTOs.Candidaturas;
using RecruitMind.Application.Interfaces;
using RecruitMind.Domain.Entities;

namespace RecruitMind.Infrastructure.Services;

public class AnaliseIaService : IAnaliseIaService
{
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient = new();

    public AnaliseIaService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<ResultadoAnaliseIa> AnalisarAsync(Vaga vaga, string textoCurriculo)
    {
        var apiKey = _configuration["Gemini:ApiKey"];
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            try
            {
                return await AnalisarComGeminiAsync(apiKey, vaga, textoCurriculo);
            }
            catch
            {
                // Se a chamada externa falhar, usa o motor local de fallback
            }
        }

        return AnalisarLocalmente(vaga, textoCurriculo);
    }

    private async Task<ResultadoAnaliseIa> AnalisarComGeminiAsync(
        string apiKey,
        Vaga vaga,
        string textoCurriculo)
    {
        var requisitosTexto = string.Join("\n", vaga.Requisitos.Select(r =>
            $"- {r.Descricao} (Obrigatório: {(r.Obrigatorio ? "Sim" : "Não")}, Peso: {r.Peso})"));

        var prompt = $@"Avalie a compatibilidade do currículo com a vaga abaixo.
Responda APENAS um JSON válido com:
{{
  ""pontuacao"": 0 a 100,
  ""justificativa"": ""texto claro em português"",
  ""criterios"": [{{ ""requisito"": ""..."", ""atendido"": true/false }}]
}}

VAGA: {vaga.Titulo}
DESCRIÇÃO: {vaga.Descricao}
REQUISITOS:
{requisitosTexto}

CURRÍCULO:
{textoCurriculo}";

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={apiKey}";
        var body = new
        {
            contents = new[] { new { parts = new[] { new { text = prompt } } } },
            generationConfig = new { responseMimeType = "application/json" }
        };

        var response = await _httpClient.PostAsJsonAsync(url, body);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var textoResposta = json
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? "{}";

        var parsed = JsonSerializer.Deserialize<JsonElement>(textoResposta);
        var pontuacao = parsed.TryGetProperty("pontuacao", out var p) ? p.GetDecimal() : 50m;
        var justificativa = parsed.TryGetProperty("justificativa", out var j)
            ? j.GetString() ?? "Análise gerada por IA."
            : "Análise gerada por IA.";

        return new ResultadoAnaliseIa
        {
            Pontuacao = Math.Clamp(pontuacao, 0, 100),
            Justificativa = justificativa,
            CriteriosJson = textoResposta,
            VersaoModelo = "gemini-2.0-flash"
        };
    }

    private static ResultadoAnaliseIa AnalisarLocalmente(Vaga vaga, string textoCurriculo)
    {
        var textoNormalizado = textoCurriculo.ToLowerInvariant();
        var requisitos = vaga.Requisitos.ToList();

        if (requisitos.Count == 0)
        {
            var temTexto = !string.IsNullOrWhiteSpace(textoCurriculo);
            return new ResultadoAnaliseIa
            {
                Pontuacao = temTexto ? 70m : 20m,
                Justificativa = temTexto
                    ? "Currículo extraído com sucesso. A vaga não possui requisitos específicos cadastrados para ponderação."
                    : "Não foi possível extrair texto suficiente do currículo.",
                CriteriosJson = "[]",
                VersaoModelo = "local-heuristico-v1"
            };
        }

        var pesoTotal = requisitos.Sum(r => Math.Max(1, r.Peso));
        var pesoAtendido = 0;
        var criterios = new List<object>();
        var atendidos = new List<string>();
        var pendentes = new List<string>();

        foreach (var req in requisitos)
        {
            var palavras = req.Descricao
                .ToLowerInvariant()
                .Split(new[] { ' ', ',', '.', ';', '/', '-', '(', ')' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(w => w.Length >= 2)
                .ToList();

            var corresponde = palavras.Any(p => textoNormalizado.Contains(p));
            if (corresponde)
            {
                pesoAtendido += Math.Max(1, req.Peso);
                atendidos.Add(req.Descricao);
            }
            else
            {
                pendentes.Add(req.Descricao);
            }

            criterios.Add(new
            {
                requisito = req.Descricao,
                obrigatorio = req.Obrigatorio,
                peso = req.Peso,
                atendido = corresponde
            });
        }

        var pontuacao = Math.Round((decimal)pesoAtendido / pesoTotal * 100m, 2);
        var sb = new StringBuilder();
        sb.Append($"Compatibilidade calculada em {pontuacao:0.##}%. ");
        if (atendidos.Count > 0)
            sb.Append($"Critérios identificados: {string.Join(", ", atendidos)}. ");
        if (pendentes.Count > 0)
            sb.Append($"Pontos não encontrados no texto: {string.Join(", ", pendentes)}.");

        return new ResultadoAnaliseIa
        {
            Pontuacao = Math.Clamp(pontuacao, 0, 100),
            Justificativa = sb.ToString().Trim(),
            CriteriosJson = JsonSerializer.Serialize(criterios),
            VersaoModelo = "local-heuristico-v1"
        };
    }
}
