
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MensageiroIF.Dominio;
using MensageiroIF.Servico;
using MensageiroIF.Infraestrutura;
using MensageiroIF.Excecoes;

namespace MensageiroIF.Cliente
{
    // Formulário principal responsável pela interação
    // do usuário com as funcionalidades do mensageiro.
    public partial class FormPrincipal : Form
    {
        // Sessão do usuário conectado.
        private SessaoDeCliente sessao;

        // Responsável pela interpretação das mensagens recebidas.
        private AnalisadorDeProtocolo analisador =
            new AnalisadorDeProtocolo();

        // Relaciona cada contato ao seu painel de conversa.
        // Evita a criação de abas duplicadas para o mesmo contato.
        private Dictionary<string, PainelDeConversa> conversas =
            new Dictionary<string, PainelDeConversa>();

        // Controla a ordem das solicitações de histórico.
        private Queue<string> historicosPendentes =
            new Queue<string>();

        // Armazena temporariamente as mensagens do histórico
        // até que o servidor confirme o término do envio.
        private List<Mensagem> mensagensHistorico =
            new List<Mensagem>();

        // Construtor padrão utilizado pelo formulário e pelo Designer.
        public FormPrincipal()
        {
            InitializeComponent();
        }

        // Recebe a sessão criada durante o login.
        public FormPrincipal(SessaoDeCliente sessao)
            : this()
        {
            this.sessao = sessao;

            ConfigurarTela();

            // Remove possíveis associações anteriores
            // antes de registrar os eventos do formulário.
            Shown -= FormPrincipal_Shown;
            Shown += FormPrincipal_Shown;

            FormClosed -= FormPrincipal_FormClosed;
            FormClosed += FormPrincipal_FormClosed;

            timerReceber.Tick -= timerReceber_Tick;
            timerReceber.Tick += timerReceber_Tick;
        }

        // Configura os componentes da interface principal.
        private void ConfigurarTela()
        {
            Text = "Mensageiro IF";

            lblUsuario.Text =
                "Usuário conectado: " + sessao.Apelido;

            lblOnline.Text = "Usuários online";

            // Configura a organização vertical dos contatos.
            flpContatos.AutoScroll = true;
            flpContatos.WrapContents = false;

            flpContatos.FlowDirection =
                FlowDirection.TopDown;

            // Remove abas e avisos iniciais.
            tabConversas.TabPages.Clear();

            lstAvisos.Items.Clear();

            // Define a consulta de novas mensagens
            // a cada 500 milissegundos.
            timerReceber.Interval = 500;
            timerReceber.Enabled = false;
        }

        // Solicita a lista de usuários quando a tela é exibida.
        private void FormPrincipal_Shown(
            object sender, EventArgs e)
        {
            try
            {
                sessao.SolicitarLista();

                // Inicia o recebimento periódico de mensagens.
                timerReceber.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Atualiza a lista de contatos conectados.
        private void AtualizarContatos(string linha)
        {
            // Remove os painéis antigos e libera seus recursos.
            while (flpContatos.Controls.Count > 0)
            {
                flpContatos.Controls[0].Dispose();
            }

            // Separa os apelidos recebidos pelo protocolo.
            string[] usuarios = linha.Split('|');

            // Ignora o primeiro campo, que representa o comando LISTA.
            for (int i = 1; i < usuarios.Length; i++)
            {
                string usuario = usuarios[i];

                // Não exibe o próprio usuário nem apelidos vazios.
                if (usuario == sessao.Apelido ||
                    string.IsNullOrWhiteSpace(usuario))
                {
                    continue;
                }

                // Cria um painel individual para cada contato.
                PainelDeContato painel =
                    new PainelDeContato();

                painel.NomeDoContato = usuario;

                // Associa a solicitação de conversa
                // à abertura da aba correspondente.
                painel.FalarSolicitado +=
                    contato => AbrirConversa(contato);

                flpContatos.Controls.Add(painel);
            }
        }

        // Abre uma conversa ou recupera uma aba já existente.
        private PainelDeConversa AbrirConversa(
            string contato, bool selecionar = true)
        {
            // Verifica se já existe uma conversa aberta.
            if (conversas.ContainsKey(contato))
            {
                PainelDeConversa existente =
                    conversas[contato];

                if (selecionar)
                {
                    tabConversas.SelectedTab =
                        existente.Parent as TabPage;
                }

                return existente;
            }

            // Cria uma nova aba para o contato.
            TabPage aba = new TabPage(contato);

            PainelDeConversa painel =
                new PainelDeConversa();

            painel.NomeDoContato = contato;
            painel.Dock = DockStyle.Fill;

            // Associa os eventos do painel às operações
            // realizadas pelo formulário principal.
            painel.EnviarSolicitado += texto =>
                EnviarMensagem(painel, texto);

            painel.ArquivoSolicitado +=
                (texto, nomeArquivo) =>
                    EnviarArquivo(
                        painel, texto, nomeArquivo);

            painel.FecharSolicitado +=
                contatoSolicitado =>
                    FecharConversa(contatoSolicitado);

            // Adiciona o painel à aba.
            aba.Controls.Add(painel);

            // Registra a conversa no dicionário.
            conversas.Add(contato, painel);

            tabConversas.TabPages.Add(aba);

            // Seleciona a aba somente quando solicitado.
            if (selecionar)
            {
                tabConversas.SelectedTab = aba;
            }

            try
            {
                // Solicita o histórico da conversa ao servidor.
                sessao.SolicitarHistorico(contato);

                // Registra a solicitação na fila de históricos.
                historicosPendentes.Enqueue(contato);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return painel;
        }

        // Fecha uma conversa e libera seus componentes gráficos.
        private void FecharConversa(string contato)
        {
            // Impede o fechamento enquanto o histórico
            // da conversa estiver sendo carregado.
            if (historicosPendentes.Contains(contato))
            {
                MessageBox.Show(
                    "Aguarde o carregamento do histórico.");

                return;
            }

            if (!conversas.ContainsKey(contato))
                return;

            PainelDeConversa painel =
                conversas[contato];

            TabPage aba =
                painel.Parent as TabPage;

            // Remove a referência da conversa no dicionário.
            conversas.Remove(contato);

            if (aba != null)
            {
                tabConversas.TabPages.Remove(aba);

                // Libera os recursos da aba e de seus componentes.
                aba.Dispose();
            }
        }

        // Solicita o envio de uma mensagem de texto.
        private void EnviarMensagem(
            PainelDeConversa painel, string texto)
        {
            // Aguarda a conclusão do carregamento do histórico
            // antes de permitir novos envios.
            if (historicosPendentes.Contains(
                painel.NomeDoContato))
            {
                MessageBox.Show(
                    "Aguarde o carregamento do histórico.");

                return;
            }

            try
            {
                // Cria a mensagem utilizando a sessão atual.
                MensagemTexto mensagem =
                    sessao.CriarMensagem(
                        painel.NomeDoContato, texto);

                // Encaminha a mensagem ao servidor.
                sessao.EnviarMensagem(mensagem);

                // Exibe a mensagem localmente após o envio ao canal,
                // sem aguardar a confirmação do servidor.
                painel.AdicionarMensagem(mensagem);

                // Limpa o campo de digitação.
                painel.LimparTexto();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erro ao enviar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // Solicita o envio de uma mensagem com anexo.
        private void EnviarArquivo(
            PainelDeConversa painel,
            string texto,
            string nomeArquivo)
        {
            if (historicosPendentes.Contains(
                painel.NomeDoContato))
            {
                MessageBox.Show(
                    "Aguarde o carregamento do histórico.");

                return;
            }

            try
            {
                // Cria uma mensagem contendo o nome do arquivo
                // e um conteúdo textual opcional.
                MensagemArquivo mensagem =
                    sessao.CriarMensagemArquivo(
                        painel.NomeDoContato,
                        texto,
                        nomeArquivo);

                // Encaminha os dados do anexo ao servidor.
                sessao.EnviarArquivo(mensagem);

                // Atualiza a conversa na interface local.
                painel.AdicionarMensagem(mensagem);

                painel.LimparTexto();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erro ao enviar anexo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // Interpreta uma mensagem de texto recebida.
        private void ReceberMensagem(string linha)
        {
            MensagemTexto mensagem =
                analisador.Analisar(linha);

            // Identifica o outro participante da conversa
            // utilizando o remetente e o destinatário.
            string contato =
                mensagem.Remetente == sessao.Apelido
                ? mensagem.Destinatario
                : mensagem.Remetente;

            // Abre ou recupera a conversa sem forçar
            // a seleção da aba correspondente.
            PainelDeConversa painel =
                AbrirConversa(contato, false);

            painel.AdicionarMensagem(mensagem);
        }

        // Interpreta uma mensagem com anexo recebida.
        private void ReceberArquivo(string linha)
        {
            MensagemArquivo mensagem =
                analisador.AnalisarArquivo(linha);

            // Identifica o contato relacionado à mensagem.
            string contato =
                mensagem.Remetente == sessao.Apelido
                ? mensagem.Destinatario
                : mensagem.Remetente;

            PainelDeConversa painel =
                AbrirConversa(contato, false);

            // Adiciona a mensagem com anexo à conversa.
            painel.AdicionarMensagem(mensagem);
        }

        // Processa os avisos automáticos enviados pelo servidor.
        private void ReceberAviso(string linha)
        {
            MensageiroIF.Dominio.MensagemSistema mensagem =
                analisador.AnalisarAviso(linha);

            // Formata o horário e o conteúdo do aviso.
            string aviso =
                mensagem.Data.ToString("HH:mm") +
                " - " + mensagem.Corpo;

            // Adiciona o aviso à lista de notificações.
            lstAvisos.Items.Add(aviso);

            // Posiciona a lista no aviso mais recente.
            lstAvisos.TopIndex =
                lstAvisos.Items.Count - 1;
        }

        // Verifica se a mensagem pertence à conversa
        // cujo histórico está sendo carregado.
        private bool PertenceAoHistorico(
            string remetente, string destinatario)
        {
            if (historicosPendentes.Count == 0)
                return false;

            // Consulta o primeiro contato da fila
            // sem remover a solicitação.
            string contato =
                historicosPendentes.Peek();

            // Verifica as mensagens enviadas.
            bool enviada =
                remetente == sessao.Apelido &&
                destinatario == contato;

            // Verifica as mensagens recebidas.
            bool recebida =
                remetente == contato &&
                destinatario == sessao.Apelido;

            return enviada || recebida;
        }

        // Processa uma mensagem de texto do histórico.
        private void ReceberHistorico(string linha)
        {
            if (historicosPendentes.Count == 0)
                return;

            // Substitui o comando HISTORICO por ENVIAR
            // para reutilizar o analisador de mensagens.
            string protocolo =
                "ENVIAR|" + linha.Substring(10);

            MensagemTexto mensagem =
                analisador.Analisar(protocolo);

            // Armazena somente mensagens da conversa esperada.
            if (PertenceAoHistorico(
                mensagem.Remetente,
                mensagem.Destinatario))
            {
                mensagensHistorico.Add(mensagem);
            }
        }

        // Processa uma mensagem com anexo do histórico.
        private void ReceberHistoricoArquivo(
            string linha)
        {
            if (historicosPendentes.Count == 0)
                return;

            // Reconstrói o formato original da mensagem
            // para reutilizar o analisador de arquivos.
            string protocolo =
                AnalisadorDeProtocolo.ARQUIVO + "|" +
                linha.Substring(
                    AnalisadorDeProtocolo
                        .HISTORICO_ARQUIVO.Length + 1);

            MensagemArquivo mensagem =
                analisador.AnalisarArquivo(protocolo);

            // Evita adicionar mensagens de outras conversas.
            if (PertenceAoHistorico(
                mensagem.Remetente,
                mensagem.Destinatario))
            {
                mensagensHistorico.Add(mensagem);
            }
        }

        // Finaliza o carregamento após receber OK|HISTORICO.
        private void FinalizarHistorico()
        {
            if (historicosPendentes.Count == 0)
                return;

            // Remove da fila a solicitação concluída.
            string contato =
                historicosPendentes.Dequeue();

            if (conversas.ContainsKey(contato))
            {
                PainelDeConversa painel =
                    conversas[contato];

                // Limpa a exibição anterior antes de
                // reconstruir a conversa com o histórico recebido.
                painel.LimparMensagens();

                // Exibe todas as mensagens recuperadas.
                foreach (Mensagem mensagem
                    in mensagensHistorico)
                {
                    painel.AdicionarMensagem(mensagem);
                }
            }

            // Limpa a coleção temporária para a próxima solicitação.
            mensagensHistorico.Clear();
        }

        // Consulta periodicamente as mensagens recebidas.
        private void timerReceber_Tick(
            object sender, EventArgs e)
        {
            // Verifica se existe uma sessão ativa.
            if (sessao == null || !sessao.Conectado)
                return;

            // Interrompe temporariamente o timer para evitar
            // novas consultas durante o processamento atual.
            timerReceber.Stop();

            try
            {
                List<string> linhas =
                    sessao.ReceberNovas();

                // Processa individualmente cada linha recebida.
                foreach (string linha in linhas)
                {
                    try
                    {
                        string comando =
                            analisador.ObterComando(linha);

                        // Direciona cada comando ao método
                        // responsável pelo seu processamento.
                        switch (comando)
                        {
                            case AnalisadorDeProtocolo.LISTA:

                                AtualizarContatos(linha);

                                break;

                            case AnalisadorDeProtocolo.ENVIAR:

                                ReceberMensagem(linha);

                                break;

                            case AnalisadorDeProtocolo.ARQUIVO:

                                ReceberArquivo(linha);

                                break;

                            case AnalisadorDeProtocolo.SISTEMA:

                                ReceberAviso(linha);

                                break;

                            case AnalisadorDeProtocolo.HISTORICO:

                                ReceberHistorico(linha);

                                break;

                            case AnalisadorDeProtocolo.HISTORICO_ARQUIVO:

                                ReceberHistoricoArquivo(linha);

                                break;

                            case AnalisadorDeProtocolo.OK:

                                // Identifica a confirmação de término
                                // do carregamento do histórico.
                                if (linha == "OK|HISTORICO")
                                {
                                    FinalizarHistorico();
                                }

                                break;

                            case AnalisadorDeProtocolo.ERRO:

                                // Apresenta os erros retornados
                                // pelo servidor.
                                MessageBox.Show(
                                    linha,
                                    "Aviso do servidor",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                break;
                        }
                    }
                    catch (ProtocoloInvalidoException ex)
                    {
                        // Trata erros de interpretação do protocolo
                        // sem interromper o processamento das demais linhas.
                        MessageBox.Show(
                            ex.Message,
                            "Protocolo inválido");
                    }
                }
            }
            catch (Exception ex)
            {
                // Trata possíveis falhas de comunicação.
                MessageBox.Show(
                    ex.Message,
                    "Erro de comunicação");
            }
            finally
            {
                // Reinicia o timer somente se o formulário
                // continuar ativo e o usuário estiver conectado.
                if (!IsDisposed &&
                    !Disposing &&
                    sessao.Conectado)
                {
                    timerReceber.Start();
                }
            }
        }

        // Interrompe o recebimento de mensagens
        // ao fechar o formulário principal.
        private void FormPrincipal_FormClosed(
            object sender, FormClosedEventArgs e)
        {
            timerReceber.Stop();
        }

        // Eventos sem implementação, mantidos para
        // preservar as possíveis associações do Designer.
        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void listBox1_SelectedIndexChanged(
            object sender, EventArgs e)
        {
        }

        private void SelectedIndexChanged(
            object sender, EventArgs e)
        {
        }
    }
}
