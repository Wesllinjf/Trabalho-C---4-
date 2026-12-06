
using System.Collections.Generic;

namespace MensageiroIF.Dominio
{
    // Representa uma conversa entre dois usuários.
    internal class Conversa
    {
        // Armazena os participantes da conversa.
        private Usuario participanteA;
        private Usuario participanteB;

        // Coleção que armazena as mensagens da conversa.
        // Utiliza a classe base Mensagem, permitindo polimorfismo.
        private List<Mensagem> mensagens =
            new List<Mensagem>();

        // Construtor responsável por definir os participantes.
        public Conversa(Usuario a, Usuario b)
        {
            participanteA = a;
            participanteB = b;
        }

        // Cria uma mensagem de texto e adiciona
        // à coleção de mensagens da conversa.
        public void Enviar(string texto, Usuario de)
        {
            MensagemTexto mensagem =
                new MensagemTexto(texto, de);

            mensagens.Add(mensagem);
        }
    }
}
