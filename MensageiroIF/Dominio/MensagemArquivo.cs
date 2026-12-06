
using System;

namespace MensageiroIF.Dominio
{
    // Representa uma mensagem que possui um arquivo associado.
    // Herda as propriedades comuns da classe Mensagem.
    public class MensagemArquivo : Mensagem
    {
        // Identifica o usuário que receberá a mensagem.
        public string Destinatario { get; set; }

        // Armazena o nome do arquivo selecionado.
        // O sistema transmite apenas o nome, não o conteúdo do arquivo.
        public string NomeArquivo { get; set; }

        // Sobrescreve o método abstrato da classe Mensagem.
        // Exibe os dados da mensagem e do anexo no console.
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
