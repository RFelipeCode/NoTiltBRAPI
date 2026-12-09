using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using TarefaSada.Data;
using TarefaSada.DTOs;
using TarefaSada.Enums;
using TarefaSada.Models;
using TarefaSada.Repositories;
using TarefaSada.Services;

namespace TarefaSada.Tests.Services;

public class TarefaServiceTests : IDisposable
{
    private readonly AppDbContext _contexto;
    private readonly TarefaService _servico;

    public TarefaServiceTests()
    {
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

        _contexto = new AppDbContext(opcoes);
        _servico = new TarefaService(new TarefaRepository(_contexto),
            NullLogger<TarefaService>.Instance);
    }

    [Fact]
    public async Task DeveCriarTarefa()
    {
        var resultado = await _servico.CriarAsync(new SalvarTarefaDto { Titulo = "  Tarefa  " });

        Assert.True(resultado.Id > 0);
        Assert.Equal("Tarefa", resultado.Titulo);
        Assert.Equal(StatusTarefa.Pendente, resultado.Status);
        Assert.Null(resultado.Descricao);
        Assert.Null(resultado.DataVencimento);
        Assert.Equal(resultado.Id, (await _contexto.Tarefas.SingleAsync()).Id);

        var segunda = await _servico.CriarAsync(new SalvarTarefaDto { Titulo = "Segunda tarefa" });
        Assert.True(segunda.Id > resultado.Id);
    }

    [Fact]
    public async Task DeveListarTarefasComFiltros()
    {
        var data = new DateOnly(2026, 12, 20);
        _contexto.Tarefas.AddRange(
            new Tarefa { Titulo = "Tarefa 1", Status = StatusTarefa.Pendente, DataVencimento = data },
            new Tarefa { Titulo = "Tarefa 2", Status = StatusTarefa.Concluida, DataVencimento = data },
            new Tarefa { Titulo = "Tarefa 3", Status = StatusTarefa.Pendente, DataVencimento = data.AddDays(1) },
            new Tarefa { Titulo = "Atividade 4", Status = StatusTarefa.Pendente, DataVencimento = data });
        await _contexto.SaveChangesAsync();

        var resultado = await _servico.ListarAsync(new FiltroTarefasDto
        {
            Status = StatusTarefa.Pendente, DataVencimento = data, Busca = "Tarefa"
        });

        Assert.Equal("Tarefa 1", Assert.Single(resultado).Titulo);
    }

    [Fact]
    public async Task DeveBuscarTarefaPorId()
    {
        var criada = await _servico.CriarAsync(new SalvarTarefaDto { Titulo = "Tarefa API" });
        _contexto.ChangeTracker.Clear();

        var resultado = await _servico.ObterPorIdAsync(criada.Id);

        Assert.NotNull(resultado);
        Assert.Equal(criada.Id, resultado.Id);
        Assert.Equal("Tarefa API", resultado.Titulo);
    }

    [Fact]
    public async Task DeveAtualizarTarefa()
    {
        var criada = await _servico.CriarAsync(new SalvarTarefaDto { Titulo = "Antigo" });

        await _servico.AtualizarAsync(criada.Id, new SalvarTarefaDto
        {
            Titulo = "Novo título", Descricao = "Nova descrição",
            DataVencimento = new DateOnly(2026, 12, 21), Status = StatusTarefa.Concluida
        });
        _contexto.ChangeTracker.Clear();
        var resultado = await _servico.ObterPorIdAsync(criada.Id);

        Assert.NotNull(resultado);
        Assert.Equal(criada.Id, resultado.Id);
        Assert.Equal("Novo título", resultado.Titulo);
        Assert.Equal("Nova descrição", resultado.Descricao);
        Assert.Equal(new DateOnly(2026, 12, 21), resultado.DataVencimento);
        Assert.Equal(StatusTarefa.Concluida, resultado.Status);
    }

    [Fact]
    public async Task DeveExcluirTarefa()
    {
        var criada = await _servico.CriarAsync(new SalvarTarefaDto { Titulo = "Excluir esta tarefa" });

        var excluida = await _servico.ExcluirAsync(criada.Id);
        _contexto.ChangeTracker.Clear();

        Assert.True(excluida);
        Assert.Null(await _servico.ObterPorIdAsync(criada.Id));
    }

    public void Dispose()
    {
        _contexto.Dispose();
    }
}
