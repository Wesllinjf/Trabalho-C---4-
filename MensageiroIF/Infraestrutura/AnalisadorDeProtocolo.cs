
using System;
using System.Globalization;
using System.Text.RegularExpressions;
using MensageiroIF.Dominio;
using MensageiroIF.Excecoes;

namespace MensageiroIF.Infraestrutura
{
    // Responsável pela montagem, interpretação e validação
    // dos comandos utilizados na comunicação do mensageiro.
    public class AnalisadorDeProtocolo
    {
        // Constantes que representam os comandos e respostas
        // reconhecidos pelo protocolo de comunicação.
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

        // Expressão regular que verifica a estrutura
        // das mensagens de texto recebidas.
        private const string PADRAO =
            @"^ENVIAR\|[^|]+\|[^|]+\|\d\d\d\d-\d\d-\d\dT\d\d:\d\d\|.*$";

        // Identifica o comando presente no primeiro campo da linha.
        public string ObterComando(string linha)
        {
            if (string.IsNullOrWhiteSpace(linha))
                throw new ProtocoloInvalidoException(
                    "Linha vazia.");

            // Remove espaços desnecessários das extremidades.
            linha = linha.Trim();

            string[] campos = linha.Split('|');

            return campos[0];
        }

        // Interpreta uma linha do protocolo e cria
        // um objeto do tipo MensagemTexto.
        public MensagemTexto Analisar(string linha)
        {
            if (string.IsNullOrWhiteSpace(linha))
                throw new ProtocoloInvalidoException(
                    "Linha vazia.");

            linha = linha.Trim();

            // Verifica se a estrutura corresponde
            // ao formato esperado pelo protocolo.
            if (!Regex.IsMatch(linha, PADRAO))
                throw new ProtocoloInvalidoException(linha);

            // Limita a divisão a cinco campos,
            // preservando barras verticais no conteúdo da mensagem.
            string[] campos =
                linha.Split(new[] { '|' }, 5);

            DateTime data;

            // Valida a existência da data e seu formato.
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

            // Converte os campos do protocolo em um objeto.
            return new MensagemTexto
            {
                Remetente = campos[1],
                Destinatario = campos[2],
                Data = data,
                Corpo = campos[4]
            };
        }

        // Monta o comando de solicitação de entrada no servidor.
        public string MontarLogin(string apelido)
        {
            return LOGIN + "|" + apelido;
        }

        // Monta o comando de solicitação da lista de usuários online.
        public string MontarListar(string apelido)
        {
            return LISTAR + "|" + apelido;
        }

        // Converte uma mensagem de texto em uma linha do protocolo.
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

        // Solicita o histórico de conversa entre dois usuários.
        public string MontarHistorico(
            string apelido, string contato)
        {
            return HISTORICO + "|" +
                apelido + "|" + contato;
        }

        // Monta o comando de desconexão do usuário.
        public string MontarSair(string apelido)
        {
            return SAIR + "|" + apelido;
        }

        // Converte um aviso do sistema em uma linha do protocolo.
        public string MontarAviso(
            MensageiroIF.Dominio.MensagemSistema mensagem)
        {
            return SISTEMA + "|" +
                mensagem.Remetente + "|" +
                mensagem.Data.ToString(
                    "yyyy-MM-ddTHH:mm",
                    CultureInfo.InvariantCulture) + "|" +
                mensagem.Prioridade + "|" +
                mensagem.Corpo;
        }

        // Interpreta e valida um aviso gerado pelo servidor.
        public MensageiroIF.Dominio.MensagemSistema AnalisarAviso(
            string linha)
        {
            if (string.IsNullOrWhiteSpace(linha))
                throw new ProtocoloInvalidoException(
                    "Aviso vazio.");

            string[] campos =
                linha.Trim().Split(new[] { '|' }, 5);

            // Verifica a quantidade de campos, o comando
            // e se o remetente informado é o servidor.
            if (campos.Length != 5 ||
                campos[0] != SISTEMA ||
                campos[1] != "servidor")
            {
                throw new ProtocoloInvalidoException(
                    "Aviso invalido.");
            }

            DateTime data;

            // Valida a data do aviso.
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

            // A prioridade deve ser um número inteiro
            // maior ou igual a um.
            if (!int.TryParse(campos[3], out prioridade) ||
                prioridade < 1)
            {
                throw new ProtocoloInvalidoException(
                    "Prioridade invalida.");
            }

            // Os avisos do sistema devem possuir conteúdo textual.
            if (string.IsNullOrWhiteSpace(campos[4]))
            {
                throw new ProtocoloInvalidoException(
                    "Conteudo do aviso vazio.");
            }

            return new MensageiroIF.Dominio.MensagemSistema
            {
                Remetente = campos[1],
                Data = data,
                Prioridade = prioridade,
                Corpo = campos[4]
            };
        }

        // Converte uma mensagem com anexo em uma linha do protocolo.
        // O campo de texto é opcional para esse tipo de mensagem.
        public string MontarArquivo(MensagemArquivo mensagem)
        {
            return ARQUIVO + "|" +
                mensagem.Remetente + "|" +
                mensagem.Destinatario + "|" +
                mensagem.Data.ToString(
                    "yyyy-MM-ddTHH:mm",
                    CultureInfo.InvariantCulture) + "|" +
                mensagem.NomeArquivo + "|" +
                (mensagem.Corpo ?? string.Empty);
        }

        // Interpreta e valida uma mensagem com anexo.
        public MensagemArquivo AnalisarArquivo(string linha)
        {
            if (string.IsNullOrWhiteSpace(linha))
                throw new ProtocoloInvalidoException(
                    "Mensagem de arquivo vazia.");

            // Divide a linha em seis campos,
            // preservando o conteúdo textual no último campo.
            string[] campos =
                linha.Trim().Split(new[] { '|' }, 6);

            // Valida a estrutura, o remetente e o destinatário.
            if (campos.Length != 6 ||
                campos[0] != ARQUIVO ||
                string.IsNullOrWhiteSpace(campos[1]) ||
                string.IsNullOrWhiteSpace(campos[2]))
            {
                throw new ProtocoloInvalidoException(
                    "Mensagem de arquivo invalida.");
            }

            DateTime data;

            // Verifica se a data possui um formato válido.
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

            // O nome do arquivo é obrigatório.
            if (string.IsNullOrWhiteSpace(campos[4]))
            {
                throw new ProtocoloInvalidoException(
                    "Nome do arquivo invalido.");
            }

            // Permite anexos sem texto, mas mantém o limite
            // de 250 caracteres e a restrição de quebra de linha.
            if (campos[5].Length > 250 ||
                campos[5].Contains("\r") ||
                campos[5].Contains("\n"))
            {
                throw new ProtocoloInvalidoException(
                    "Conteudo da mensagem invalido.");
            }

            // Cria o objeto com os dados recebidos pelo protocolo.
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
