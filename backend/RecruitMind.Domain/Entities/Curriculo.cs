namespace RecruitMind.Domain.Entities;

public class Curriculo
{
    public Guid CurriculoId { get; set; } = Guid.NewGuid();
    public Guid CandidatoId { get; set; }
    public string NomeArquivo { get; set; } = string.Empty;
    public string TipoMime { get; set; } = string.Empty;
    public string CaminhoPrivado { get; set; } = string.Empty;
    public string? TextoExtraido { get; set; }
    public DateTime EnviadoEm { get; set; } = DateTime.UtcNow;
    public string StatusProcessamento { get; set; } = "pendente"; // 'pendente' | 'processando' | 'concluido' | 'erro'

    public Candidato Candidato { get; set; } = null!;
}
