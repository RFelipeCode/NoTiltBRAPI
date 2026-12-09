using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TarefaSada.Data;
using TarefaSada.Repositories;
using TarefaSada.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(opcoes =>
{
    opcoes.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(allowIntegerValues: false));
});

builder.Services.AddDbContext<AppDbContext>(opcoes =>
    opcoes.UseInMemoryDatabase("TarefasDb"));
builder.Services.AddScoped<ITarefaRepository, TarefaRepository>();
builder.Services.AddScoped<ITarefaService, TarefaService>();

var app = builder.Build();

app.UseExceptionHandler(error =>
{
    error.Run(async contexto =>
    {
        contexto.Response.StatusCode = 500;
        await contexto.Response.WriteAsJsonAsync(new { mensagem = "Ocorreu um erro interno. Tente novamente." });
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseStaticFiles();
    app.UseSwaggerUI(opcoes =>
        opcoes.SwaggerEndpoint("/swagger/tarefas.json", "TarefaSada v1"));
}

app.MapControllers();
app.Run();
