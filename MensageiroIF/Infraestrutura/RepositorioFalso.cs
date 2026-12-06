
using System.Collections.Generic;
using MensageiroIF.Contratos;
using MensageiroIF.Dominio;

namespace MensageiroIF.Infraestrutura
{
    // Simula um repositório de mensagens para testes unitários.
    public class RepositorioFalso : IRepositorioDeMensagens
    {
        // Registra quantas vezes o método Guardar foi chamado.
        // O valor só pode ser alterado dentro da própria classe.
        public int ContadorChamadas { get; private set; } = 0;

        // Simula o armazenamento de uma mensagem,
        // incrementando o contador de chamadas.
        public void Guardar(Mensagem m)
        {
            ContadorChamadas++;
        }

        // Retorna mensagens fixas para simular
        // a recuperação de dados de um repositório.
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
