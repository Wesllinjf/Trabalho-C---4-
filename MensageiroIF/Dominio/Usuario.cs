
using System.Collections.Generic;

namespace MensageiroIF.Dominio
{
    // Representa um usuário do mensageiro.
    public class Usuario
    {
        // Identifica o usuário por meio de seu apelido.
        public string Apelido { get; set; } = string.Empty;

        // Lista privada que armazena os contatos do usuário.
        // O acesso é controlado pela própria classe.
        private List<Usuario> contatos =
            new List<Usuario>();

        // Adiciona outro usuário à lista de contatos.
        public void AdicionarContato(Usuario outro)
        {
            contatos.Add(outro);
        }

        // Construtor responsável por inicializar o apelido.
        public Usuario(string apelido)
        {
            Apelido = apelido;
        }

        // Compara dois objetos Usuario com base no apelido.
        // Usuários com o mesmo apelido são considerados iguais.
        public override bool Equals(object obj)
        {
            if (obj is Usuario outro)
            {
                return Apelido == outro.Apelido;
            }

            return false;
        }

        // Gera o código hash com base no apelido,
        // mantendo a consistência com o método Equals.
        public override int GetHashCode()
        {
            return Apelido.GetHashCode();
        }
    }
}
