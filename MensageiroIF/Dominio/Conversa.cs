using System.Collections.Generic;

namespace MensageiroIF.Dominio
{
    internal class Conversa
    {
        private Usuario participanteA;
        private Usuario participanteB;

        private List<Mensagem> mensagens =
            new List<Mensagem>();

        public Conversa(Usuario a, Usuario b)
        {
            participanteA = a;
            participanteB = b;
        }

        public void Enviar(string texto, Usuario de)
        {
            MensagemTexto mensagem =
                new MensagemTexto(texto, de);

            mensagens.Add(mensagem);
        }
    }
}
