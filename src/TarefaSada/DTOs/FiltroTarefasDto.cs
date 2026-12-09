using System.ComponentModel.DataAnnotations;
using TarefaSada.Enums;

namespace TarefaSada.DTOs;

public class FiltroTarefasDto
{
    [EnumDataType(typeof(StatusTarefa), ErrorMessage = "O status informado é inválido.")]
    public StatusTarefa? Status { get; set; }

    public DateOnly? DataVencimento { get; set; }

    [StringLength(150, ErrorMessage = "A busca deve ter no máximo 150 caracteres.")]
    public string? Busca { get; set; }
}
