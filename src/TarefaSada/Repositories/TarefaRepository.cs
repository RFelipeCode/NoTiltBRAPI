using Microsoft.EntityFrameworkCore;
using TarefaSada.Data;
using TarefaSada.Enums;
using TarefaSada.Models;

namespace TarefaSada.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private readonly AppDbContext _contexto;

    public TarefaRepository(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<Tarefa>> ListarAsync(StatusTarefa? status, DateOnly? dataVencimento, string? busca)
    {
        var consulta = _contexto.Tarefas.AsNoTracking();

        if (status.HasValue)
            consulta = consulta.Where(tarefa => tarefa.Status == status.Value);

        if (dataVencimento.HasValue)
            consulta = consulta.Where(tarefa => tarefa.DataVencimento == dataVencimento.Value);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLowerInvariant();
            consulta = consulta.Where(tarefa => tarefa.Titulo.ToLower().Contains(termo) ||
                (tarefa.Descricao != null && tarefa.Descricao.ToLower().Contains(termo)));
        }

        return await consulta.OrderBy(tarefa => tarefa.DataVencimento == null)
            .ThenBy(tarefa => tarefa.DataVencimento)
            .ThenBy(tarefa => tarefa.Titulo)
            .ThenBy(tarefa => tarefa.Id)
            .ToListAsync();
    }

    public async Task<Tarefa?> ObterPorIdAsync(int id)
    {
        return await _contexto.Tarefas.FindAsync(id);
    }

    public async Task AdicionarAsync(Tarefa tarefa)
    {
        _contexto.Tarefas.Add(tarefa);
        await _contexto.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Tarefa tarefa)
    {
        _contexto.Tarefas.Update(tarefa);
        await _contexto.SaveChangesAsync();
    }

    public async Task RemoverAsync(Tarefa tarefa)
    {
        _contexto.Tarefas.Remove(tarefa);
        await _contexto.SaveChangesAsync();
    }
}
