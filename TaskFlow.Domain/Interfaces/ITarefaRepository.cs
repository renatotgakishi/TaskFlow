using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Domain.Interfaces
{

    public interface ITarefaRepository
    {
        Task<TarefaAgendada?> ObterPorIdAsync(Guid id);
        Task<List<TarefaAgendada>> ObterTodasAsync();
        Task AdicionarAsync(TarefaAgendada tarefa);
        Task AtualizarAsync(TarefaAgendada tarefa);
        Task RemoverAsync(Guid id);
    }
}
