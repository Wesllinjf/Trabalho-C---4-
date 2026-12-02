using System.Collections.Generic;

namespace MensageiroIF.Dominio
{
    public class Usuario
    {
        public string Apelido { get; set; } = string.Empty;

        private List<Usuario> contatos = 
            new List<Usuario>();

        public void AdicionarContato(Usuario outro)
        {
            contatos.Add(outro);
        }

        public Usuario(string apelido)
        {
            Apelido = apelido;
        }

        public override bool Equals(object obj)
        {
            if(obj is Usuario outro)
            {
                return Apelido == outro.Apelido;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return Apelido.GetHashCode();
        }
    }
}