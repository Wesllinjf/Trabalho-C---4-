using System;

namespace MensageiroIF.Dominio
{
    public class MensagemSistema : Mensagem
    {
        public int Prioridade  { get; set; }

        public override void Exibir()
        {
            Console.WriteLine(
                "[SISTEMA]" + Corpo);
        }
    }
}
