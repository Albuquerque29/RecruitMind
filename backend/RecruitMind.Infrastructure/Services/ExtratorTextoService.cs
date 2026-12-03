using System.Text;
using DocumentFormat.OpenXml.Packaging;
using RecruitMind.Application.Interfaces;
using UglyToad.PdfPig;

namespace RecruitMind.Infrastructure.Services;

public class ExtratorTextoService : IExtratorTextoService
{
    public Task<string> ExtrairTextoAsync(Stream arquivo, string tipoMime, string nomeArquivo)
    {
        var extensao = Path.GetExtension(nomeArquivo).ToLowerInvariant();

        if (extensao == ".pdf")
        {
            using var pdf = PdfDocument.Open(arquivo);
            var sb = new StringBuilder();
            foreach (var page in pdf.GetPages())
            {
                sb.AppendLine(page.Text);
            }
            return Task.FromResult(sb.ToString().Trim());
        }

        if (extensao == ".docx")
        {
            using var doc = WordprocessingDocument.Open(arquivo, false);
            var texto = doc.MainDocumentPart?.Document?.Body?.InnerText ?? string.Empty;
            return Task.FromResult(texto.Trim());
        }

        throw new NotSupportedException($"Formato não suportado para extração: {extensao}");
    }
}
