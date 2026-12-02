using System.Collections.Generic;
using MensageiroIF.Dominio;

namespace MensageiroIF.Contratos 
{
    public interface IRepositorioDeMensagens
    {
        void Guardar(Mensagem m);

        List<Mensagem> Listar();
    }
}
