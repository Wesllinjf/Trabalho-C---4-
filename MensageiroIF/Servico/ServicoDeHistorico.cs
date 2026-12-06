
using System.Collections.Generic;
using MensageiroIF.Dominio;
using MensageiroIF.Contratos;
using MensageiroIF.Excecoes;

namespace MensageiroIF.Servico
{
    // Responsável pela validação, armazenamento
    // e recuperação do histórico de mensagens.
    public class ServicoDeHistorico
    {
        // Utiliza uma interface para permitir diferentes
        // implementações de armazenamento.
        private IRepositorioDeMensagens repo;

        // Recebe o repositório por injeção de dependência.
        public ServicoDeHistorico(IRepositorioDeMensagens r)
        {
            repo = r;
        }

        // Retorna a quantidade total de mensagens armazenadas.
        public int Resumo()
        {
            return repo.Listar().Count;
        }

        // Valida uma mensagem antes de encaminhá-la ao repositório.
        public void AdicionarMensagem(Mensagem m)
        {
            // Impede o armazenamento de objetos nulos.
            if (m == null)
            {
                throw new ProtocoloInvalidoException(
                    "Mensagem invalida.");
            }

            // Substitui um conteúdo nulo por uma string vazia.
            m.Corpo = m.Corpo ?? string.Empty;

            // Somente mensagens com anexos podem possuir
            // conteúdo textual vazio.
            if (!(m is MensagemArquivo) &&
                string.IsNullOrWhiteSpace(m.Corpo))
            {
                throw new ProtocoloInvalidoException(
                    "A mensagem esta vazia.");
            }

            // Garante o limite máximo de 250 caracteres.
            if (m.Corpo.Length > 250)
            {
                throw new ProtocoloInvalidoException(
                    "A mensagem passa de 250 caracteres.");
            }

            // Impede quebras de linha que possam comprometer
            // a estrutura do protocolo de comunicação.
            if (m.Corpo.Contains("\r") ||
                m.Corpo.Contains("\n"))
            {
                throw new ProtocoloInvalidoException(
                    "A mensagem nao pode conter quebra de linha.");
            }

            // Aplica as validações específicas
            // de acordo com o tipo de mensagem.
            if (m is MensagemTexto texto)
            {
                // Mensagens de texto exigem um destinatário.
                if (string.IsNullOrWhiteSpace(
                    texto.Destinatario))
                {
                    throw new ProtocoloInvalidoException(
                        "Destinatario invalido.");
                }
            }
            else if (m is MensagemArquivo arquivo)
            {
                // Mensagens com anexos também exigem destinatário.
                if (string.IsNullOrWhiteSpace(
                    arquivo.Destinatario))
                {
                    throw new ProtocoloInvalidoException(
                        "Destinatario invalido.");
                }

                // Valida o nome do arquivo e impede caracteres
                // que possam comprometer o protocolo ou indicar caminhos.
                if (string.IsNullOrWhiteSpace(
                        arquivo.NomeArquivo) ||
                    arquivo.NomeArquivo.Contains("|") ||
                    arquivo.NomeArquivo.Contains("\r") ||
                    arquivo.NomeArquivo.Contains("\n") ||
                    arquivo.NomeArquivo.Contains("\\") ||
                    arquivo.NomeArquivo.Contains("/"))
                {
                    throw new ProtocoloInvalidoException(
                        "Nome do arquivo invalido.");
                }
            }
            else if (m is MensageiroIF.Dominio.MensagemSistema sistema)
            {
                // Os avisos devem identificar o servidor como
                // remetente e possuir prioridade válida.
                if (sistema.Prioridade < 1 ||
                    sistema.Remetente != "servidor")
                {
                    throw new ProtocoloInvalidoException(
                        "Aviso do sistema invalido.");
                }
            }
            else
            {
                // Rejeita tipos de mensagem não reconhecidos.
                throw new ProtocoloInvalidoException(
                    "Tipo de mensagem invalido.");
            }

            // Armazena a mensagem somente após todas as validações.
            repo.Guardar(m);
        }

        // Cria uma mensagem de texto e encaminha
        // para o método responsável pela validação e armazenamento.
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

        // Recupera todas as mensagens armazenadas no repositório.
        public List<Mensagem> ObterHistorico()
        {
            return repo.Listar();
        }
    }
}
