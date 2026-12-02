
using System;
using System.Globalization;
using System.Text.RegularExpressions;
using MensageiroIF.Dominio;
using MensageiroIF.Excecoes;

namespace MensageiroIF.Infraestrutura
{
    public class AnalisadorDeProtocolo
    {
        public const string HISTORICO_ARQUIVO = "HISTORICO_ARQUIVO";
        public const string LOGIN = "LOGIN";
        public const string LISTAR = "LISTAR";
        public const string ENVIAR = "ENVIAR";
        public const string SISTEMA = "SISTEMA";
        public const string ARQUIVO = "ARQUIVO";
        public const string HISTORICO = "HISTORICO";
        public const string SAIR = "SAIR";
        public const string OK = "OK";
        public const string LISTA = "LISTA";
        public const string ERRO = "ERRO";

        private const string PADRAO =
            @"^ENVIAR\|[^|]+\|[^|]+\|\d\d\d\d-\d\d-\d\dT\d\d:\d\d\|.*$";

        public string ObterComando(string linha)
        {
            if (string.IsNullOrWhiteSpace(linha))
            {
                throw new ProtocoloInvalidoException(
                    "Linha vazia.");
            }

            linha = linha.Trim();

            string[] campos = linha.Split('|');

            return campos[0];
        }

        public MensagemTexto Analisar(string linha)
        {
            if (string.IsNullOrWhiteSpace(linha))
            {
                throw new ProtocoloInvalidoException(
                    "Linha vazia.");
            }

            linha = linha.Trim();

            if (!Regex.IsMatch(linha, PADRAO))
            {
                throw new ProtocoloInvalidoException(linha);
            }

            string[] campos =
                linha.Split(new[] { '|' }, 5);

            DateTime data;

            if (!DateTime.TryParseExact(
                campos[3],
                "yyyy-MM-ddTHH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out data))
            {
                throw new ProtocoloInvalidoException(
                    "Data invalida.");
            }

            return new MensagemTexto
            {
                Remetente = campos[1],
                Destinatario = campos[2],
                Data = data,
                Corpo = campos[4]
            };
        }

        public string MontarLogin(string apelido)
        {
            return LOGIN + "|" + apelido;
        }

        public string MontarListar(string apelido)
        {
            return LISTAR + "|" + apelido;
        }

        public string MontarEnvio(MensagemTexto mensagem)
        {
            return ENVIAR + "|" +
                mensagem.Remetente + "|" +
                mensagem.Destinatario + "|" +
                mensagem.Data.ToString(
                    "yyyy-MM-ddTHH:mm",
                    CultureInfo.InvariantCulture) + "|" +
                mensagem.Corpo;
        }

        public string MontarHistorico(
            string apelido, string contato)
        {
            return HISTORICO + "|" +
                apelido + "|" + contato;
        }

        public string MontarSair(string apelido)
        {
            return SAIR + "|" + apelido;
        }

        public string MontarAviso(MensagemSistema mensagem)
        {
            return SISTEMA + "|" +
                mensagem.Remetente + "|" +
                mensagem.Data.ToString(
                    "yyyy-MM-ddTHH:mm",
                    CultureInfo.InvariantCulture) + "|" +
                mensagem.Prioridade + "|" +
                mensagem.Corpo;
        }

        public MensagemSistema AnalisarAviso(string linha)
        {
            if (string.IsNullOrWhiteSpace(linha))
            {
                throw new ProtocoloInvalidoException(
                    "Aviso vazio.");
            }

            string[] campos =
                linha.Trim().Split(new[] { '|' }, 5);

            if (campos.Length != 5 ||
                campos[0] != SISTEMA ||
                campos[1] != "servidor")
            {
                throw new ProtocoloInvalidoException(
                    "Aviso invalido.");
            }

            DateTime data;

            if (!DateTime.TryParseExact(
                campos[2],
                "yyyy-MM-ddTHH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out data))
            {
                throw new ProtocoloInvalidoException(
                    "Data invalida.");
            }

            int prioridade;

            if (!int.TryParse(campos[3], out prioridade) ||
                prioridade < 1)
            {
                throw new ProtocoloInvalidoException(
                    "Prioridade invalida.");
            }

            if (string.IsNullOrWhiteSpace(campos[4]))
            {
                throw new ProtocoloInvalidoException(
                    "Conteudo do aviso vazio.");
            }

            return new MensagemSistema
            {
                Remetente = campos[1],
                Data = data,
                Prioridade = prioridade,
                Corpo = campos[4]
            };
        }

        public string MontarArquivo(MensagemArquivo mensagem)
        {
            return ARQUIVO + "|" +
                mensagem.Remetente + "|" +
                mensagem.Destinatario + "|" +
                mensagem.Data.ToString(
                    "yyyy-MM-ddTHH:mm",
                    CultureInfo.InvariantCulture) + "|" +
                mensagem.NomeArquivo + "|" +
                mensagem.Corpo;
        }

        public MensagemArquivo AnalisarArquivo(string linha)
        {
            if (string.IsNullOrWhiteSpace(linha))
            {
                throw new ProtocoloInvalidoException(
                    "Mensagem de arquivo vazia.");
            }

            string[] campos =
                linha.Trim().Split(new[] { '|' }, 6);

            if (campos.Length != 6 ||
                campos[0] != ARQUIVO ||
                string.IsNullOrWhiteSpace(campos[1]) ||
                string.IsNullOrWhiteSpace(campos[2]))
            {
                throw new ProtocoloInvalidoException(
                    "Mensagem de arquivo invalida.");
            }

            DateTime data;

            if (!DateTime.TryParseExact(
                campos[3],
                "yyyy-MM-ddTHH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out data))
            {
                throw new ProtocoloInvalidoException(
                    "Data invalida.");
            }

            if (string.IsNullOrWhiteSpace(campos[4]))
            {
                throw new ProtocoloInvalidoException(
                    "Nome do arquivo invalido.");
            }

            if (string.IsNullOrWhiteSpace(campos[5]) ||
                campos[5].Length > 250)
            {
                throw new ProtocoloInvalidoException(
                    "Conteudo da mensagem invalido.");
            }

            return new MensagemArquivo
            {
                Remetente = campos[1],
                Destinatario = campos[2],
                Data = data,
                NomeArquivo = campos[4],
                Corpo = campos[5]
            };
        }
    }
}
