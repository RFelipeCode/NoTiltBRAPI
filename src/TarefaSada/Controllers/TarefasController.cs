using Microsoft.AspNetCore.Mvc;
using TarefaSada.DTOs;
using TarefaSada.Services;

namespace TarefaSada.Controllers;

[ApiController]
[Route("api/tarefas")]
public class TarefasController : ControllerBase
{
    private readonly ITarefaService _servico;

    public TarefasController(ITarefaService servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<List<TarefaDto>>> Listar([FromQuery] FiltroTarefasDto filtro)
    {
        var tarefas = await _servico.ListarAsync(filtro);
        return Ok(tarefas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TarefaDto>> ObterPorId(int id)
    {
        var tarefa = await _servico.ObterPorIdAsync(id);
        if (tarefa == null)
            return NotFound(new { mensagem = "Tarefa não encontrada." });

        return Ok(tarefa);
    }

    [HttpPost]
    public async Task<ActionResult<TarefaDto>> Criar(SalvarTarefaDto dados)
    {
        var tarefa = await _servico.CriarAsync(dados);
        return StatusCode(201, tarefa);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TarefaDto>> Atualizar(int id, SalvarTarefaDto dados)
    {
        var tarefa = await _servico.AtualizarAsync(id, dados);
        if (tarefa == null)
            return NotFound(new { mensagem = "Tarefa não encontrada." });

        return Ok(tarefa);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var excluida = await _servico.ExcluirAsync(id);
        if (!excluida)
            return NotFound(new { mensagem = "Tarefa não encontrada." });

        return NoContent();
    }
}
