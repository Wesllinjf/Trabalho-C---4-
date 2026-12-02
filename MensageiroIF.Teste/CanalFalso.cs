using System.Collections.Generic;
using MensageiroIF.Contratos;

namespace MensageiroIF.Teste
{
    public class CanalFalso : ICanalDeComunicacao
    {
        private Dictionary<string, List<string>> caixas =
            new Dictionary<string, List<string>>();

        public void Enviar(string destinatario, string linha)
        {
            if (!caixas.ContainsKey(destinatario))
            {
                caixas.Add(
                    destinatario, new List<string>());
            }

            caixas[destinatario].Add(linha);
        }

        public List<string> ReceberNovas(string apelido)
        {
            if (!caixas.ContainsKey(apelido))
            {
                return new List<string>();
            }

            List<string> linhas =
                new List<string>(caixas[apelido]);

            caixas[apelido].Clear();

            return linhas;
        }
    }
}
