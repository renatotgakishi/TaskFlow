using Hangfire;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Services;

public class AgendamentoService : IAgendamentoService
{
    private readonly ITarefaRepository _repository;
    private readonly IExecutorDeTarefa _executor;

    public AgendamentoService(ITarefaRepository repository, IExecutorDeTarefa executor)
    {
        _repository = repository;
        _executor = executor;
    }

    public async Task<Guid> AgendarTarefaAsync(TarefaAgendada tarefa)
    {
        tarefa.Id = Guid.NewGuid();
        tarefa.DataCriacao = DateTime.Now;
        tarefa.Status = "Pendente";

        // Persistir tarefa
        await _repository.AdicionarAsync(tarefa);

        // Agendar execução
        if (tarefa.TipoDeAgendamento == "Unico")
        {
            BackgroundJob.Schedule(() => ExecutarTarefa(tarefa.Id), tarefa.DataHoraExecucao!.Value);
        }
        else if (tarefa.TipoDeAgendamento == "Recorrente")
        {
            tarefa.IdentificadorHangfire = $"tarefa-{tarefa.Id}";
            RecurringJob.AddOrUpdate(tarefa.IdentificadorHangfire,
                () => ExecutarTarefa(tarefa.Id),
                tarefa.ExpressaoCron!);
        }

        // Atualizar tarefa com identificador (se recorrente)
        await _repository.AtualizarAsync(tarefa);

        return tarefa.Id;
    }

    // Método chamado pelo Hangfire
    public async Task ExecutarTarefa(Guid tarefaId)
    {
        var tarefa = await _repository.ObterPorIdAsync(tarefaId);
        if (tarefa is null) return;

        try
        {
            tarefa.Status = "Executada";
            tarefa.DataUltimaExecucao = DateTime.Now;

            await _executor.ExecutarAsync(tarefa);
            tarefa.LogExecucao = $"Executada com sucesso em {DateTime.Now}";
        }
        catch (Exception ex)
        {
            tarefa.Status = "Falhou";
            tarefa.LogExecucao = $"Erro: {ex.Message}";
        }

        await _repository.AtualizarAsync(tarefa);
    }
}


