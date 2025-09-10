using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Infrastructure.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private readonly ApplicationDbContext _context;

    public TarefaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TarefaAgendada?> ObterPorIdAsync(Guid id)
    {
        return await _context.TarefasAgendadas.FindAsync(id);
    }

    public async Task<List<TarefaAgendada>> ObterTodasAsync()
    {
        return await _context.TarefasAgendadas
            .OrderByDescending(t => t.DataCriacao)
            .ToListAsync();
    }

    public async Task AdicionarAsync(TarefaAgendada tarefa)
    {
        await _context.TarefasAgendadas.AddAsync(tarefa);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(TarefaAgendada tarefa)
    {
        _context.TarefasAgendadas.Update(tarefa);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Guid id)
    {
        var tarefa = await ObterPorIdAsync(id);
        if (tarefa is not null)
        {
            _context.TarefasAgendadas.Remove(tarefa);
            await _context.SaveChangesAsync();
        }
    }
}
