using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TaskFlow.Domain.ValueObjects
{
    public class Parametros
    {
        public Dictionary<string, string> Valores { get; private set; } = new();

        public Parametros(Dictionary<string, string> valores)
        {
            Valores = valores ?? new();
        }

        public static Parametros FromJson(string json)
        {
            var valores = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            return new Parametros(valores ?? new());
        }

        public string ToJson()
        {
            return JsonSerializer.Serialize(Valores);
        }
        public string? Get(string chave)
        {
            return Valores.TryGetValue(chave, out var valor) ? valor : null;
        }

        public void Set(string chave, string valor)
        {
            Valores[chave] = valor;
        }
    }
}
