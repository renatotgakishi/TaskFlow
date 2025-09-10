using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Interfaces;
using System.Text.Json;

namespace TaskFlow.Infrastructure.Executor
{
    public class ExecutorDeTarefa : IExecutorDeTarefa
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ExecutorDeTarefa(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task ExecutarAsync(TarefaAgendada tarefa)
        {
            if (tarefa.TipoDeExecucao == "ApiExterna") // Apenas para teste, remova depois
                await ExecutarApiExterna(tarefa);
            else if (tarefa.TipoDeExecucao == "MetodoLocal")
                await ExecutarMetodoLocal(tarefa);
            else if (tarefa.TipoDeExecucao == "Script")
                await ExecutarScript(tarefa);
            
        }

        private Task ExecutarMetodoLocal(TarefaAgendada tarefa)
        {
            // Exemplo simplificado — idealmente usar DI ou reflexão
            if (tarefa.NomeDaAcao == "SendEmailAllCliente")
            {
                Console.WriteLine("Executando envio de e-mail para todos os clientes...");
                // await _emailService.EnviarParaTodos(); // se estiver injetado
            }

            return Task.CompletedTask;
        }

        private async Task ExecutarApiExterna(TarefaAgendada tarefa)
        {
            var parametros = tarefa.ParametrosJson ?? "{}";
            var client = _httpClientFactory.CreateClient();
            var request = new HttpRequestMessage(HttpMethod.Post, tarefa.NomeDaAcao)
            {
                Content = new StringContent(parametros, Encoding.UTF8, "application/json")
            };

            var response = await client.SendAsync(request);
            var log = $"Status: {response.StatusCode}, Body: {await response.Content.ReadAsStringAsync()}";
            Console.WriteLine(log);
        }
        private Task ExecutarScript(TarefaAgendada tarefa)
        {
            var caminhoScript = tarefa.NomeDaAcao;
            var parametros = JsonSerializer.Deserialize<Dictionary<string, string>>(tarefa.ParametrosJson ?? "{}");

            var argumentos = string.Join(" ", parametros.Select(p => $"{p.Key}={p.Value}"));

            var processo = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = caminhoScript,
                    Arguments = argumentos,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            processo.Start();
            var output = processo.StandardOutput.ReadToEnd();
            var error = processo.StandardError.ReadToEnd();
            processo.WaitForExit();

            Console.WriteLine($"Output: {output}");
            if (!string.IsNullOrWhiteSpace(error))
                Console.WriteLine($"Erro: {error}");

            return Task.CompletedTask;
        }

    }
}