using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;


namespace TaskFlow.Infrastructure;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<TarefaAgendada> TarefasAgendadas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TarefaAgendada>().HasKey(t => t.Id);
        // Aqui você pode configurar mapeamentos adicionais se quiser

        modelBuilder.Entity<TarefaAgendada>()
      .Property(t => t.TipoDeExecucao)
      .HasConversion<string>();

        modelBuilder.Entity<TarefaAgendada>()
            .Property(t => t.TipoDeAgendamento)
            .HasConversion<string>();

        modelBuilder.Entity<TarefaAgendada>()
            .Property(t => t.Status)
            .HasConversion<string>();
    }

    public void EnsureDatabaseCreated()
    {
        this.Database.EnsureCreated();
    }
}
