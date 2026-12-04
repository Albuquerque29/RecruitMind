namespace RecruitMind.Application.DTOs.Vagas;

public class RequisitoDto
{
    public Guid RequisitoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public bool Obrigatorio { get; set; }
    public int Peso { get; set; }
}

public class VagaDto
{
    public Guid VagaId { get; set; }
    public Guid EmpresaId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? Localizacao { get; set; }
    public string? Modalidade { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CriadaEm { get; set; }
    public DateTime? EncerradaEm { get; set; }
    public List<RequisitoDto> Requisitos { get; set; } = new();
}

public class CriarRequisitoRequest
{
    public string Descricao { get; set; } = string.Empty;
    public string Tipo { get; set; } = "tecnico";
    public bool Obrigatorio { get; set; } = true;
    public int Peso { get; set; } = 1;
}

public class CriarVagaRequest
{
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? Localizacao { get; set; }
    public string? Modalidade { get; set; }
    public List<CriarRequisitoRequest> Requisitos { get; set; } = new();
}

public class AtualizarStatusVagaRequest
{
    public string Status { get; set; } = string.Empty;
}
