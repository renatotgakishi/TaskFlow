using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Domain.ValueObjects
{
    public class ExpressaoCron
    {
        public string Valor { get; private set; }

        public ExpressaoCron(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException("Expressão CRON não pode ser vazia.");

            // Validação básica (pode ser expandida com regex ou biblioteca externa)
            if (!valor.Trim().Contains(" "))
                throw new ArgumentException("Expressão CRON inválida.");

            Valor = valor.Trim();
        }

        public override string ToString() => Valor;
    }
}
