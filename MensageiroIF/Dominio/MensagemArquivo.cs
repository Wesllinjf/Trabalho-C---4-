using System;

namespace MensageiroIF.Dominio
{
    public class MensagemArquivo : Mensagem
    {
        public string Destinatario { get; set; }
        public string NomeArquivo { get; set; }

        public override void Exibir()
        {
            Console.WriteLine(
                $"\n[ARQUIVO] - {Remetente} - {Corpo}:");

            Console.WriteLine(
                $"Destinatario: {Destinatario}");

            Console.WriteLine(
                $"Arquivo: {NomeArquivo}");
        }
    }
}
