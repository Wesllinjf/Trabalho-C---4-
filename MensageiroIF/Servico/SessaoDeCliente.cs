
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using MensageiroIF.Contratos;
using MensageiroIF.Dominio;
using MensageiroIF.Infraestrutura;

namespace MensageiroIF.Servico
{
    // Gerencia a sessão do usuário e sua comunicação com o servidor.
    public class SessaoDeCliente
    {
        // Canal utilizado para enviar e receber mensagens.
        private ICanalDeComunicacao canal;

        // Responsável pela montagem dos comandos do protocolo.
        private AnalisadorDeProtocolo analisador =
            new AnalisadorDeProtocolo();

        // Armazena mensagens recebidas durante o processo de login
        // para serem processadas posteriormente.
        private List<string> pendentes =
            new List<string>();

        // Mantém o arquivo de bloqueio aberto durante a sessão.
        private FileStream bloqueioSessao;

        // Impede que duas tentativas de login ocorram simultaneamente
        // na mesma instância da sessão.
        private bool entrando;

        // Propriedades que representam o estado atual da sessão.
        public string Apelido { get; private set; }

        public bool Conectado { get; private set; }

        public string UltimoErro { get; private set; }

        // Recebe o canal de comunicação por injeção de dependência.
        public SessaoDeCliente(ICanalDeComunicacao canal)
        {
            this.canal = canal;
        }

        // Valida o formato do apelido e impede a utilização
        // do nome reservado ao servidor.
        private bool ApelidoValido(string apelido)
        {
            return !string.IsNullOrWhiteSpace(apelido)
                && Regex.IsMatch(
                    apelido, @"^[a-zA-Z0-9_-]+$")
                && !apelido.Equals(
                    "servidor",
                    StringComparison.OrdinalIgnoreCase);
        }

        // Utiliza um arquivo de bloqueio para impedir
        // sessões simultâneas com o mesmo apelido.
        private bool BloquearSessao()
        {
            // O bloqueio por arquivo é utilizado apenas
            // quando o canal de comunicação é CanalArquivo.
            if (!(canal is CanalArquivo))
                return true;

            string pasta = @"C:\MensageiroIF";

            Directory.CreateDirectory(pasta);

            string caminho = Path.Combine(
                pasta,
                "sessao_" + Apelido + ".lock");

            try
            {
                // Mantém acesso exclusivo ao arquivo
                // durante toda a sessão do usuário.
                bloqueioSessao = new FileStream(
                    caminho,
                    FileMode.OpenOrCreate,
                    FileAccess.ReadWrite,
                    FileShare.None);

                return true;
            }
            catch (IOException ex)
            {
                // Identifica erros de compartilhamento
                // ou bloqueio de arquivo no Windows.
                int codigo = ex.HResult & 0xFFFF;

                if (codigo == 32 || codigo == 33)
                {
                    UltimoErro = "ERRO|APELIDO_EM_USO";

                    return false;
                }

                // Propaga outros erros de arquivo.
                throw;
            }
        }

        // Libera o arquivo de bloqueio ao finalizar a sessão.
        private void LiberarSessao()
        {
            if (bloqueioSessao != null)
            {
                bloqueioSessao.Dispose();

                bloqueioSessao = null;
            }
        }

        // Inicia o processo de conexão do usuário ao servidor.
        public bool Entrar(
            string apelido, Action atualizarInterface)
        {
            if (Conectado || entrando)
                return false;

            UltimoErro = string.Empty;

            if (!ApelidoValido(apelido))
            {
                UltimoErro = "Apelido invalido.";

                return false;
            }

            // Padroniza o apelido em letras minúsculas.
            Apelido = apelido.ToLowerInvariant();

            entrando = true;

            try
            {
                if (!BloquearSessao())
                    return false;

                return EntrarInterno(atualizarInterface);
            }
            finally
            {
                // Finaliza o estado de tentativa de login,
                // independentemente do resultado.
                entrando = false;

                if (!Conectado)
                {
                    LiberarSessao();

                    pendentes.Clear();
                }
            }
        }

        // Envia a solicitação de login e aguarda
        // a confirmação do servidor.
        private bool EntrarInterno(
            Action atualizarInterface)
        {
            pendentes.Clear();

            // Descarta respostas restantes de sessões anteriores.
            canal.ReceberNovas(Apelido);

            // Envia o comando LOGIN ao servidor.
            canal.Enviar(
                "servidor",
                analisador.MontarLogin(Apelido));

            Debug.WriteLine(
                "[CLIENTE] Login enviado: " + Apelido);

            // Controla o tempo máximo de espera pela resposta.
            Stopwatch relogio = Stopwatch.StartNew();

            // Aguarda a resposta por até 15 segundos.
            while (relogio.ElapsedMilliseconds < 15000)
            {
                List<string> linhas =
                    canal.ReceberNovas(Apelido);

                foreach (string linha in linhas)
                {
                    // Remove espaços e uma eventual marca
                    // Unicode BOM antes de comparar a resposta.
                    string resposta = linha.Trim()
                        .TrimStart('\uFEFF').Trim();

                    // Registra informações para diagnóstico.
                    Debug.WriteLine(
                        "[CLIENTE] Recebido: [" + resposta + "]");

                    Debug.WriteLine(
                        "[CLIENTE] Tamanho: " + resposta.Length);

                    // Confirma que o servidor aceitou o login.
                    if (resposta == "OK|LOGIN")
                    {
                        Conectado = true;

                        Debug.WriteLine(
                            "[CLIENTE] Login confirmado.");
                    }
                    else if (!Conectado &&
                             resposta.StartsWith("ERRO|"))
                    {
                        // Armazena o erro retornado pelo servidor.
                        UltimoErro = resposta;

                        return false;
                    }
                    else
                    {
                        // Preserva outras mensagens recebidas
                        // durante o processo de login.
                        pendentes.Add(linha);
                    }
                }

                if (Conectado)
                    return true;

                // Permite que a interface processe eventos
                // enquanto aguarda a resposta do servidor.
                if (atualizarInterface != null)
                    atualizarInterface();

                // Evita consultas contínuas sem intervalo.
                Thread.Sleep(50);
            }

            Debug.WriteLine(
                "[CLIENTE] Tempo de espera esgotado.");

            UltimoErro =
                "O servidor nao respondeu.";

            return false;
        }

        // Garante que determinadas operações sejam realizadas
        // somente por usuários conectados.
        private void VerificarConexao()
        {
            if (!Conectado)
            {
                throw new InvalidOperationException(
                    "Usuario nao conectado.");
            }
        }

        // Solicita ao servidor a lista de usuários online.
        public void SolicitarLista()
        {
            VerificarConexao();

            canal.Enviar(
                "servidor",
                analisador.MontarListar(Apelido));
        }

        // Valida o destinatário e o conteúdo da mensagem.
        // O parâmetro permitirVazio é utilizado nos anexos.
        private void ValidarMensagem(
            string destinatario,
            string texto,
            bool permitirVazio = false)
        {
            if (!ApelidoValido(destinatario))
            {
                throw new ArgumentException(
                    "Destinatario invalido.");
            }

            // Trata conteúdos nulos como strings vazias.
            texto = texto ?? string.Empty;

            // Mensagens comuns não podem possuir texto vazio.
            if (!permitirVazio &&
                string.IsNullOrWhiteSpace(texto))
            {
                throw new ArgumentException(
                    "Mensagem vazia.");
            }

            // Aplica o limite de caracteres do mensageiro.
            if (texto.Length > 250)
            {
                throw new ArgumentException(
                    "Limite de 250 caracteres.");
            }

            // Impede quebras de linha no conteúdo
            // para preservar a estrutura do protocolo.
            if (texto.Contains("\r") ||
                texto.Contains("\n"))
            {
                throw new ArgumentException(
                    "A mensagem deve ter uma unica linha.");
            }
        }

        // Verifica se o nome do arquivo é válido.
        private void ValidarNomeArquivo(
            string nomeArquivo)
        {
            if (string.IsNullOrWhiteSpace(nomeArquivo))
            {
                throw new ArgumentException(
                    "Nome do arquivo invalido.");
            }

            // Verifica caracteres que não são permitidos
            // em nomes de arquivos no sistema operacional.
            if (nomeArquivo.IndexOfAny(
                Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new ArgumentException(
                    "Nome do arquivo invalido.");
            }
        }

        // Cria uma mensagem de texto utilizando
        // os dados do usuário conectado.
        public MensagemTexto CriarMensagem(
            string destinatario, string texto)
        {
            VerificarConexao();

            ValidarMensagem(destinatario, texto);

            return new MensagemTexto
            {
                Remetente = Apelido,

                Destinatario =
                    destinatario.ToLowerInvariant(),

                Corpo = texto,

                Data = DateTime.Now
            };
        }

        // Valida e encaminha uma mensagem de texto ao servidor.
        public void EnviarMensagem(
            MensagemTexto mensagem)
        {
            VerificarConexao();

            // Verifica se a mensagem pertence ao usuário conectado.
            if (mensagem == null ||
                mensagem.Remetente != Apelido)
            {
                throw new ArgumentException(
                    "Mensagem invalida.");
            }

            ValidarMensagem(
                mensagem.Destinatario,
                mensagem.Corpo);

            // O servidor será responsável pelo roteamento
            // da mensagem até o destinatário.
            canal.Enviar(
                "servidor",
                analisador.MontarEnvio(mensagem));
        }

        // Cria uma mensagem com anexo.
        // O conteúdo textual é opcional para esse tipo de mensagem.
        public MensagemArquivo CriarMensagemArquivo(
            string destinatario,
            string texto,
            string nomeArquivo)
        {
            VerificarConexao();

            ValidarMensagem(destinatario, texto, true);

            ValidarNomeArquivo(nomeArquivo);

            return new MensagemArquivo
            {
                Remetente = Apelido,

                Destinatario =
                    destinatario.ToLowerInvariant(),

                Corpo = texto ?? string.Empty,

                NomeArquivo = nomeArquivo,

                Data = DateTime.Now
            };
        }

        // Encaminha uma mensagem com anexo ao servidor.
        // O protocolo transmite o nome do arquivo,
        // e não seu conteúdo binário.
        public void EnviarArquivo(
            MensagemArquivo mensagem)
        {
            VerificarConexao();

            if (mensagem == null ||
                mensagem.Remetente != Apelido)
            {
                throw new ArgumentException(
                    "Mensagem de arquivo invalida.");
            }

            // Permite que o conteúdo textual esteja vazio.
            ValidarMensagem(
                mensagem.Destinatario,
                mensagem.Corpo, true);

            ValidarNomeArquivo(
                mensagem.NomeArquivo);

            mensagem.Corpo =
                mensagem.Corpo ?? string.Empty;

            canal.Enviar(
                "servidor",
                analisador.MontarArquivo(mensagem));
        }

        // Solicita ao servidor o histórico de uma conversa.
        public void SolicitarHistorico(string contato)
        {
            VerificarConexao();

            if (!ApelidoValido(contato))
            {
                throw new ArgumentException(
                    "Contato invalido.");
            }

            canal.Enviar(
                "servidor",
                analisador.MontarHistorico(
                    Apelido, contato.ToLowerInvariant()));
        }

        // Recupera as novas mensagens destinadas ao usuário.
        public List<string> ReceberNovas()
        {
            VerificarConexao();

            List<string> novas =
                canal.ReceberNovas(Apelido);

            // Recupera também as mensagens que ficaram
            // pendentes durante o login.
            List<string> linhas =
                new List<string>(pendentes);

            linhas.AddRange(novas);

            // Evita processar novamente as mensagens pendentes.
            pendentes.Clear();

            return linhas;
        }

        // Encerra a sessão do usuário e informa o servidor.
        public void Sair()
        {
            if (!Conectado)
                return;

            try
            {
                canal.Enviar(
                    "servidor",
                    analisador.MontarSair(Apelido));
            }
            finally
            {
                // Garante a limpeza do estado local da sessão
                // mesmo que ocorra um erro de comunicação.
                Conectado = false;

                pendentes.Clear();

                LiberarSessao();
            }
        }
    }
}
