using TarefaSada.Enums;

namespace TarefaSada.DTOs;

public class TarefaDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateOnly? DataVencimento { get; set; }
    public StatusTarefa Status { get; set; }
}
