using System.ComponentModel.DataAnnotations;
using TarefaSada.Enums;

namespace TarefaSada.DTOs;

public class SalvarTarefaDto
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(150, ErrorMessage = "O título deve ter no máximo 150 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "A descrição deve ter no máximo 2000 caracteres.")]
    public string? Descricao { get; set; }

    public DateOnly? DataVencimento { get; set; }

    [EnumDataType(typeof(StatusTarefa), ErrorMessage = "O status informado é inválido.")]
    public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;
}
