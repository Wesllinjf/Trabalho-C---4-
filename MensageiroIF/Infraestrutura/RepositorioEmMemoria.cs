using System.Collections.Generic;
using MensageiroIF.Contratos;
using MensageiroIF.Dominio;

namespace MensageiroIF.Infraestrutura
{
    public class RepositorioEmMemoria : IRepositorioDeMensagens
    {
        private List<Mensagem> _mensagens = 
            new List<Mensagem>();
        
        public void Guardar(Mensagem m)
        {
            _mensagens.Add(m);
        }
       

        public List<Mensagem> Listar()
        {
            return new List<Mensagem>(_mensagens);
        }
    }
}
