
using System.Collections.Generic;
using MensageiroIF.Dominio;

namespace MensageiroIF.Contratos
{
    // Define o contrato para armazenamento e recuperação de mensagens.
    // Permite utilizar diferentes implementações de repositório.
    public interface IRepositorioDeMensagens
    {
        // Armazena uma mensagem no repositório.
        // Aceita qualquer tipo derivado da classe Mensagem.
        void Guardar(Mensagem m);

        // Retorna uma lista das mensagens armazenadas.
        List<Mensagem> Listar();
    }
}
