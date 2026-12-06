
using System;

namespace MensageiroIF.Dominio
{
    // Classe abstrata que representa uma mensagem do mensageiro.
    // Define as propriedades comuns aos diferentes tipos de mensagem.
    public abstract class Mensagem
    {
        // Identifica o usuário que enviou a mensagem.
        public string Remetente { get; set; }

        // Armazena a data e o horário da mensagem.
        public DateTime Data { get; set; }

        // Armazena o conteúdo textual da mensagem.
        public string Corpo { get; set; }

        // Gera um código hash com base no remetente.
        public override int GetHashCode()
        {
            return Remetente.GetHashCode();
        }

        // Compara duas mensagens pelo remetente.
        public bool Equals(Mensagem outra)
        {
            return Remetente == outra.Remetente;
        }

        // Método abstrato que deve ser implementado pelas classes filhas.
        // Permite que cada tipo de mensagem tenha sua própria exibição.
        public abstract void Exibir();

        // Retorna uma representação textual da mensagem,
        // contendo o remetente, o horário e o conteúdo.
        public override string ToString()
        {
            return $"{Remetente} ({Data:HH:mm}): {Corpo}";
        }
    }
}
