using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Helper
{
    public static class CatalogoDeAcoes
    {
        public static List<AcaoDisponivel> Todas => new()
    {
        new AcaoDisponivel
        {
            Nome = "SendEmailAllCliente",
            Descricao = "Envia e-mail para todos os clientes",
            TipoDeExecucao = TipoDeExecucao.MetodoLocal,
            ParametrosEsperados = new() { "Segmento", "Assunto" }
        },
        new AcaoDisponivel
        {
            Nome = "AtualizarCRM",
            Descricao = "Chama API externa do CRM",
            TipoDeExecucao = TipoDeExecucao.ApiExterna,
            ParametrosEsperados = new() { "Token", "ClienteId" }
        },
        new AcaoDisponivel
        {
            Nome = "BackupBanco",
            Descricao = "Executa script de backup",
            TipoDeExecucao = TipoDeExecucao.Script,
            ParametrosEsperados = new() { "Caminho", "Destino" }
        }
    };
    }

}
