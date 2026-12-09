using TarefaSada.DTOs;
using TarefaSada.Models;
using TarefaSada.Repositories;

namespace TarefaSada.Services;

public class TarefaService : ITarefaService
{
    private readonly ITarefaRepository _repositorio;
    private readonly ILogger<TarefaService> _logger;

    public TarefaService(ITarefaRepository repositorio, ILogger<TarefaService> logger)
    {
        _repositorio = repositorio;
        _logger = logger;
    }

    public async Task<List<TarefaDto>> ListarAsync(FiltroTarefasDto filtro)
    {
        var tarefas = await _repositorio.ListarAsync(filtro.Status, filtro.DataVencimento,
            filtro.Busca);
        return tarefas.Select(ConverterParaDto).ToList();
    }

    public async Task<TarefaDto?> ObterPorIdAsync(int id)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(id);
        return tarefa == null ? null : ConverterParaDto(tarefa);
    }

    public async Task<TarefaDto> CriarAsync(SalvarTarefaDto dados)
    {
        var tarefa = new Tarefa();
        Preencher(tarefa, dados);

        await _repositorio.AdicionarAsync(tarefa);
        _logger.LogInformation("Tarefa {TarefaId} criada.", tarefa.Id);
        return ConverterParaDto(tarefa);
    }

    public async Task<TarefaDto?> AtualizarAsync(int id, SalvarTarefaDto dados)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(id);
        if (tarefa == null)
            return null;

        Preencher(tarefa, dados);
        await _repositorio.AtualizarAsync(tarefa);
        _logger.LogInformation("Tarefa {TarefaId} atualizada.", id);
        return ConverterParaDto(tarefa);
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(id);
        if (tarefa == null)
            return false;

        await _repositorio.RemoverAsync(tarefa);
        _logger.LogInformation("Tarefa {TarefaId} excluída.", id);
        return true;
    }

    private static void Preencher(Tarefa tarefa, SalvarTarefaDto dados)
    {
        tarefa.Titulo = dados.Titulo.Trim();
        tarefa.Descricao = string.IsNullOrWhiteSpace(dados.Descricao) ? null : dados.Descricao.Trim();
        tarefa.DataVencimento = dados.DataVencimento;
        tarefa.Status = dados.Status;
    }

    private static TarefaDto ConverterParaDto(Tarefa tarefa)
    {
        return new TarefaDto
        {
            Id = tarefa.Id,
            Titulo = tarefa.Titulo,
            Descricao = tarefa.Descricao,
            DataVencimento = tarefa.DataVencimento,
            Status = tarefa.Status
        };
    }
}
