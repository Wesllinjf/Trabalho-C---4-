using System;
 
namespace MensageiroIF.Excecoes
{
    public class ProtocoloInvalidoException : Exception
    {
        public ProtocoloInvalidoException(string mensagem)
            : base(mensagem)
        {
        }

    }

}
