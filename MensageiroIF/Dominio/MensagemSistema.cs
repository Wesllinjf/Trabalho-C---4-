
using System;

namespace MensageiroIF.Dominio
{
    // Representa uma mensagem de aviso gerada pelo servidor.
    // Herda as propriedades comuns da classe Mensagem.
    public class MensagemSistema : Mensagem
    {
        // Indica o nível de prioridade do aviso.
        public int Prioridade { get; set; }

        // Sobrescreve o método abstrato da classe Mensagem.
        // Exibe o conteúdo do aviso no console do servidor.
        public override void Exibir()
        {
            Console.WriteLine(
                "[SISTEMA]" + Corpo);
        }
    }
}
