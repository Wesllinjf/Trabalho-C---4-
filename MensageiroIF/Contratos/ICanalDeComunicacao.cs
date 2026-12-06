
using System.Collections.Generic;

namespace MensageiroIF.Contratos
{
    // Define o contrato de comunicação entre cliente e servidor.
    // Permite diferentes implementações do canal de comunicação.
    public interface ICanalDeComunicacao
    {
        // Envia uma linha do protocolo ao destinatário informado.
        void Enviar(string destinatario, string linha);

        // Retorna as novas mensagens destinadas ao usuário informado.
        List<string> ReceberNovas(string apelido);
    }
}
