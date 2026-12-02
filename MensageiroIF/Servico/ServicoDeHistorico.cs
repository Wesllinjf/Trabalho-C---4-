
using System.Collections.Generic;
using MensageiroIF.Dominio;
using MensageiroIF.Contratos;
using MensageiroIF.Excecoes;

namespace MensageiroIF.Servico
{
    public class ServicoDeHistorico
    {
        private IRepositorioDeMensagens repo;

        public ServicoDeHistorico(
            IRepositorioDeMensagens r)
        {
            repo = r;
        }

        public int Resumo()
        {
            return repo.Listar().Count;
        }

        public void AdicionarMensagem(Mensagem m)
        {
            if (m == null)
            {
                throw new ProtocoloInvalidoException(
                    "Mensagem invalida.");
            }

            if (string.IsNullOrWhiteSpace(m.Corpo))
            {
                throw new ProtocoloInvalidoException(
                    "A mensagem esta vazia.");
            }

            if (m.Corpo.Length > 250)
            {
                throw new ProtocoloInvalidoException(
                    "A mensagem passa de 250 caracteres.");
            }

            if (m.Corpo.Contains("\r") ||
                m.Corpo.Contains("\n"))
            {
                throw new ProtocoloInvalidoException(
                    "A mensagem nao pode conter quebra de linha.");
            }

            if (m is MensagemTexto texto)
            {
                if (string.IsNullOrWhiteSpace(
                    texto.Destinatario))
                {
                    throw new ProtocoloInvalidoException(
                        "Destinatario invalido.");
                }
            }
            else if (m is MensagemArquivo arquivo)
            {
                if (string.IsNullOrWhiteSpace(
                    arquivo.Destinatario))
                {
                    throw new ProtocoloInvalidoException(
                        "Destinatario invalido.");
                }

                if (string.IsNullOrWhiteSpace(
                    arquivo.NomeArquivo))
                {
                    throw new ProtocoloInvalidoException(
                        "Nome do arquivo invalido.");
                }

                if (arquivo.NomeArquivo.Contains("|") ||
                    arquivo.NomeArquivo.Contains("\r") ||
                    arquivo.NomeArquivo.Contains("\n") ||
                    arquivo.NomeArquivo.Contains("\\") ||
                    arquivo.NomeArquivo.Contains("/"))
                {
                    throw new ProtocoloInvalidoException(
                        "Nome do arquivo invalido.");
                }
            }
            else if (m is MensagemSistema sistema)
            {
                if (sistema.Prioridade < 1 ||
                    sistema.Remetente != "servidor")
                {
                    throw new ProtocoloInvalidoException(
                        "Aviso do sistema invalido.");
                }
            }
            else
            {
                throw new ProtocoloInvalidoException(
                    "Tipo de mensagem invalido.");
            }

            repo.Guardar(m);
        }

        public void Registrar(
            string texto,
            Usuario autor,
            string destinatario)
        {
            MensagemTexto mensagem =
                new MensagemTexto(texto, autor);

            mensagem.Destinatario = destinatario;

            AdicionarMensagem(mensagem);
        }

        public List<Mensagem> ObterHistorico()
        {
            return repo.Listar();
        }
    }
}
