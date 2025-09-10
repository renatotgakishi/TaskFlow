using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.ApiService.Endpoints
{
    public static class TarefaEndpoints
    {
        public static void MapTarefaEndpoints(this WebApplication app)
        {
            app.MapPost("/tarefas", async (TarefaAgendada tarefa, IAgendamentoService service) =>
            {
                var id = await service.AgendarTarefaAsync(tarefa);
                return Results.Created($"/tarefas/{id}", new { id });
            });


            app.MapGet("/tarefas", async (ITarefaRepository repo) =>
            {
                var tarefas = await repo.ObterTodasAsync();
                return Results.Ok(tarefas);
            });


            app.MapGet("/tarefas/{id:guid}", async (Guid id, ITarefaRepository repo) =>
            {
                var tarefa = await repo.ObterPorIdAsync(id);
                return tarefa is not null ? Results.Ok(tarefa) : Results.NotFound();
            });


            app.MapPost("/tarefas/{id:guid}/executar", async (Guid id, IAgendamentoService service) =>
            {
                await service.ExecutarTarefa(id);
                return Results.Ok(new { status = "Executada (manual)" });
            });

        }
    }
}
