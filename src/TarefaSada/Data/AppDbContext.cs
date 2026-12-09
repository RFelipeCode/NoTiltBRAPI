using Microsoft.EntityFrameworkCore;
using TarefaSada.Models;

namespace TarefaSada.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opcoes) : base(opcoes)
    {
    }

    public DbSet<Tarefa> Tarefas { get; set; }
}
