using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities
{
    public   class TarefaAgendada
    {
        public Guid Id { get; set; }
        public string Descricao { get; set; }
        public string NomeDaAcao { get; set; }
        public string TipoDeExecucao { get; set; }
        public string TipoDeAgendamento { get; set; }

        public DateTime? DataHoraExecucao { get; set; } // Para execução única
        public string? ExpressaoCron { get; set; }       // Para recorrente
        public string? IdentificadorHangfire { get; set; }

        public string? ParametrosJson { get; set; }
        public string Status { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataUltimaExecucao { get; set; }
        public string? LogExecucao { get; set; }
    }
}
