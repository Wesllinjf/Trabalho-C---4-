using System.Collections.Generic;
using MensageiroIF.Contratos;
using MensageiroIF.Dominio;

namespace MensageiroIF.Infraestrutura
{
    public class RepositorioFalso : IRepositorioDeMensagens
    {
        public int ContadorChamadas { get; private set; } = 0;

        public void Guardar(Mensagem m)
        {
            ContadorChamadas++;
        }

        public List<Mensagem> Listar()
        {
            List<Mensagem> fixas = new List<Mensagem>
            {
                new MensagemTexto
                {
                    Remetente = "Teste1",
                    Corpo = "Mensagem fixa 1"
                },

                new MensagemTexto
                {
                    Remetente = "Teste2",
                    Corpo = "Mensagem fixa 2"
                }
            };

            return fixas;
        }
    }
}
