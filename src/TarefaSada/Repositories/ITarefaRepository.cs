using TarefaSada.Enums;
using TarefaSada.Models;

namespace TarefaSada.Repositories;

public interface ITarefaRepository
{
    Task<List<Tarefa>> ListarAsync(StatusTarefa? status, DateOnly? dataVencimento, string? busca);
    Task<Tarefa?> ObterPorIdAsync(int id);
    Task AdicionarAsync(Tarefa tarefa);
    Task AtualizarAsync(Tarefa tarefa);
    Task RemoverAsync(Tarefa tarefa);
}
