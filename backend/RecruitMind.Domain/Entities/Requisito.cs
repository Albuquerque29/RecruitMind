namespace RecruitMind.Domain.Entities;

public class Requisito
{
    public Guid RequisitoId { get; set; } = Guid.NewGuid();
    public Guid VagaId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public bool Obrigatorio { get; set; } = true;
    public int Peso { get; set; } = 1;

    public Vaga Vaga { get; set; } = null!;
}
