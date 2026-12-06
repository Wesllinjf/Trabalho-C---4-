
using System;

namespace MensageiroIF.Excecoes
{
    // Exceção personalizada utilizada quando uma mensagem
    // ou comando não respeita as regras do protocolo.
    public class ProtocoloInvalidoException : Exception
    {
        // Recebe a descrição do erro e encaminha
        // a mensagem ao construtor da classe base Exception.
        public ProtocoloInvalidoException(string mensagem)
            : base(mensagem)
        {
        }
    }
}
