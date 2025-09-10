using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Helper
{
    public class AcaoDisponivel
    {
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public TipoDeExecucao TipoDeExecucao { get; set; }
        public List<string> ParametrosEsperados { get; set; } = new();
    }

}
