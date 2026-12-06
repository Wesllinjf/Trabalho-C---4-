
using System.Collections.Generic;
using MensageiroIF.Contratos;
using MensageiroIF.Dominio;

namespace MensageiroIF.Infraestrutura
{
    // Implementa o armazenamento temporário de mensagens em memória,
    // seguindo o contrato IRepositorioDeMensagens.
    public class RepositorioEmMemoria : IRepositorioDeMensagens
    {
        // Lista privada que armazena os diferentes tipos de mensagem.
        private List<Mensagem> _mensagens =
            new List<Mensagem>();

        // Adiciona uma mensagem à coleção em memória.
        public void Guardar(Mensagem m)
        {
            _mensagens.Add(m);
        }

        // Retorna uma nova lista com as mensagens armazenadas.
        // Evita que alterações na estrutura da lista retornada
        // modifiquem diretamente a coleção interna.
        public List<Mensagem> Listar()
        {
            return new List<Mensagem>(_mensagens);
        }
    }
}
