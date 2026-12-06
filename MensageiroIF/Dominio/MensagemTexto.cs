
using System;

namespace MensageiroIF.Dominio
{
    // Representa uma mensagem de texto enviada entre usuarios.
    // Herda as propriedades e os comportamentos da classe Mensagem.
    public class MensagemTexto : Mensagem
    {
        // Identifica o usuario que recebera a mensagem.
        public string Destinatario { get; set; }

        // Construtor vazio que permite inicializar
        // as propriedades individualmente.
        public MensagemTexto() { }

        // Construtor que recebe o texto e o usuario remetente.
        // Registra automaticamente a data e o horario da mensagem.
        public MensagemTexto(string texto, Usuario de)
        {
            Corpo = texto;
            Remetente = de.Apelido;
            Data = DateTime.Now;
        }

        // Implementa o metodo abstrato da classe Mensagem.
        // Exibe a mensagem de texto no console.
        public override void Exibir()
        {
            Console.WriteLine($"\n[TEXTO] - {Remetente} ({Data:HH:mm}): {Corpo}");
        }
    }
}
