using System.Collections.Generic;

namespace MensageiroIF.Contratos
{
    public interface ICanalDeComunicacao
    {
        void Enviar(string destinatario, string linha);

        List<string> ReceberNovas(string apelido);
    }
}
