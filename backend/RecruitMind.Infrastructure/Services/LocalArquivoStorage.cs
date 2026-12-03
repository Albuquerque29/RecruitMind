using RecruitMind.Application.Interfaces;

namespace RecruitMind.Infrastructure.Services;

public class LocalArquivoStorage : IArquivoStorage
{
    private readonly string _pastaBase;

    public LocalArquivoStorage()
    {
        _pastaBase = Path.Combine(Directory.GetCurrentDirectory(), "storage", "curriculos");
        Directory.CreateDirectory(_pastaBase);
    }

    public async Task<string> SalvarAsync(Stream conteudo, string nomeArquivoOriginal)
    {
        var extensao = Path.GetExtension(nomeArquivoOriginal);
        var nomeSeguro = $"{Guid.NewGuid()}{extensao}";
        var caminhoCompleto = Path.Combine(_pastaBase, nomeSeguro);

        await using var fileStream = new FileStream(caminhoCompleto, FileMode.Create, FileAccess.Write);
        await conteudo.CopyToAsync(fileStream);

        return caminhoCompleto;
    }

    public Task<Stream> AbrirLeituraAsync(string caminhoPrivado)
    {
        Stream stream = new FileStream(caminhoPrivado, FileMode.Open, FileAccess.Read);
        return Task.FromResult(stream);
    }
}
