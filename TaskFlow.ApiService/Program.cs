using Hangfire;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskFlow.ApiService.Endpoints;
using TaskFlow.Application.Services;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Interfaces;
using TaskFlow.Infrastructure;
using TaskFlow.Infrastructure.Executor;
using TaskFlow.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

//logging
builder.Logging.AddConsole();

// Aspire: integrações padrão (telemetry, health, etc.)
builder.AddServiceDefaults();

// Aspire: cliente SQL Server (conectado ao recurso "SmartRunDb")
builder.AddSqlServerClient("TaskFlowDb-v3");

// Serviços da aplicação
builder.Services.AddProblemDetails();

// Registrar DbContext com conexão injetada pelo Aspire
builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
{
    var connection = sp.GetRequiredService<SqlConnection>();
    options.UseSqlServer(connection);
});

// Registrar repositório e executor
builder.Services.AddScoped<ITarefaRepository, TarefaRepository>();
builder.Services.AddScoped<IExecutorDeTarefa, ExecutorDeTarefa>();

builder.Services.AddScoped<IAgendamentoService, AgendamentoService>();

var connectionString = builder.Configuration.GetConnectionString("TaskFlowDb-v3");

builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(connectionString));

builder.Services.AddHangfireServer();

// build
var app = builder.Build();

// Aplicar migrações pendentes ao iniciar a aplicação
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
 //   db.Database.Migrate();
}

// Middleware padrão
app.UseExceptionHandler();
app.UseRouting();
app.UseHangfireDashboard("/hangfire");


// criar banco
app.MapGet("/create_db", () =>
 {
     using var scope = app.Services.CreateScope();
     var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
     dbContext.EnsureDatabaseCreated();
     return "Banco de dados e tabelas criados";
 }
);

// recriar 
app.MapPost("/recriar-tabela", async (ApplicationDbContext db) =>
{
    try
    {
        // 1. Deletar a tabela (se existir)
        await db.Database.ExecuteSqlRawAsync("DROP TABLE IF EXISTS [TarefasAgendadas]");

        // 2. Recriar a estrutura do banco com base no modelo
        var created = db.Database.EnsureCreated();

        return Results.Ok(new
        {
            TabelaDeletada = true,
            TabelaRecriada = created,
            Mensagem = "Tabela TarefasAgendadas foi recriada com sucesso"
        });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Erro ao recriar tabela: {ex.Message}");
    }
});


//Endpoint
app.MapGet("/check_tables", (ApplicationDbContext db) =>
{
    var model = db.Model.GetEntityTypes().Select(e => e.GetTableName());
    return Results.Ok(model);
});

app.MapGet("/tabela_info", (ApplicationDbContext db) =>
{
    var colunas = db.Model.FindEntityType(typeof(TarefaAgendada))?
        .GetProperties()
        .Select(p => new
        {
            Nome = p.Name,
            Tipo = p.ClrType.Name,
            Nullable = p.IsNullable
        });

    return Results.Ok(colunas);
});


app.MapPost("/seed_tarefa", async (ApplicationDbContext db) =>
{
    var tarefa = new TarefaAgendada
    {
        Id = Guid.NewGuid(),
        DataCriacao = DateTime.Now,
        DataHoraExecucao = DateTime.Now.AddMinutes(10),
        DataUltimaExecucao = null,
        Descricao = "Tarefa de teste via seed",
        ExpressaoCron = "0 0 * * *", // exemplo de cron
        IdentificadorHangfire = "job-123",
        LogExecucao = "Execução simulada com sucesso",
        NomeDaAcao = "SendEmailAllCliente",
        ParametrosJson = "{\"Segmento\":\"Teste\"}",
        Status = "Pendente",
        TipoDeAgendamento = "Unico",
        TipoDeExecucao = "MetodoLocal"
    };

    db.TarefasAgendadas.Add(tarefa);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        tarefa.Id,
        tarefa.Descricao,
        tarefa.Status,
        tarefa.TipoDeExecucao,
        tarefa.DataHoraExecucao
    });
});


app.MapTarefaEndpoints();


// Endpoint de exemplo (pode remover depois)
string[] summaries = ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];


app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// Aspire: health check e observabilidade
app.MapDefaultEndpoints();

app.Run();

// Modelo de exemplo (pode remover depois)
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
