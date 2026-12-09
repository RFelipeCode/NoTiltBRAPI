using TarefaSada.DTOs;

namespace TarefaSada.Services;

public interface ITarefaService
{
    Task<List<TarefaDto>> ListarAsync(FiltroTarefasDto filtro);
    Task<TarefaDto?> ObterPorIdAsync(int id);
    Task<TarefaDto> CriarAsync(SalvarTarefaDto dados);
    Task<TarefaDto?> AtualizarAsync(int id, SalvarTarefaDto dados);
    Task<bool> ExcluirAsync(int id);
}
