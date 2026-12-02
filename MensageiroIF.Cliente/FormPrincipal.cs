
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MensageiroIF.Dominio;
using MensageiroIF.Servico;
using MensageiroIF.Infraestrutura;

namespace MensageiroIF.Cliente
{
    public partial class FormPrincipal : Form
    {
        private SessaoDeCliente sessao;

        private AnalisadorDeProtocolo analisador =
            new AnalisadorDeProtocolo();

        private Dictionary<string, PainelDeConversa> conversas =
            new Dictionary<string, PainelDeConversa>();

        private Queue<string> historicosPendentes =
            new Queue<string>();

        private List<MensagemTexto> mensagensHistorico =
            new List<MensagemTexto>();

        public FormPrincipal()
        {
            InitializeComponent();
        }

        public FormPrincipal(SessaoDeCliente sessao)
            : this()
        {
            this.sessao = sessao;

            ConfigurarTela();

            Shown -= FormPrincipal_Shown;
            Shown += FormPrincipal_Shown;

            FormClosed -= FormPrincipal_FormClosed;
            FormClosed += FormPrincipal_FormClosed;

            timerReceber.Tick -= timerReceber_Tick;
            timerReceber.Tick += timerReceber_Tick;
        }

        private void ConfigurarTela()
        {
            Text = "Mensageiro IF";

            lblUsuario.Text =
                "Usuário conectado: " + sessao.Apelido;

            lblOnline.Text = "Usuários online";

            flpContatos.AutoScroll = true;
            flpContatos.WrapContents = false;
            flpContatos.FlowDirection =
                FlowDirection.TopDown;

            tabConversas.TabPages.Clear();

            timerReceber.Interval = 500;
            timerReceber.Enabled = false;
        }

        private void FormPrincipal_Shown(
            object sender, EventArgs e)
        {
            try
            {
                sessao.SolicitarLista();
                timerReceber.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AtualizarContatos(string linha)
        {
            while (flpContatos.Controls.Count > 0)
            {
                flpContatos.Controls[0].Dispose();
            }

            string[] usuarios = linha.Split('|');

            for (int i = 1; i < usuarios.Length; i++)
            {
                string usuario = usuarios[i];

                if (usuario == sessao.Apelido ||
                    string.IsNullOrWhiteSpace(usuario))
                {
                    continue;
                }

                PainelDeContato painel =
                    new PainelDeContato();

                painel.NomeDoContato = usuario;

                painel.FalarSolicitado +=
                    contato => AbrirConversa(contato);

                flpContatos.Controls.Add(painel);
            }
        }

        private PainelDeConversa AbrirConversa(
            string contato, bool selecionar = true)
        {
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

            TabPage aba = new TabPage(contato);

            PainelDeConversa painel =
                new PainelDeConversa();

            painel.NomeDoContato = contato;
            painel.Dock = DockStyle.Fill;

            painel.EnviarSolicitado += texto =>
                EnviarMensagem(painel, texto);

            aba.Controls.Add(painel);

            conversas.Add(contato, painel);
            tabConversas.TabPages.Add(aba);

            if (selecionar)
                tabConversas.SelectedTab = aba;

            try
            {
                sessao.SolicitarHistorico(contato);
                historicosPendentes.Enqueue(contato);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return painel;
        }

        private void EnviarMensagem(
            PainelDeConversa painel, string texto)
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
                MensagemTexto mensagem =
                    sessao.CriarMensagem(
                        painel.NomeDoContato, texto);

                painel.AdicionarMensagem(mensagem);

                sessao.EnviarMensagem(mensagem);

                painel.LimparTexto();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erro ao enviar");
            }
        }

        private void ReceberMensagem(string linha)
        {
            MensagemTexto mensagem =
                analisador.Analisar(linha);

            string contato =
                mensagem.Remetente == sessao.Apelido
                ? mensagem.Destinatario
                : mensagem.Remetente;

            PainelDeConversa painel =
                AbrirConversa(contato, false);

            painel.AdicionarMensagem(mensagem);
        }

        private void ReceberHistorico(string linha)
        {
            if (historicosPendentes.Count == 0)
                return;

            string protocolo =
                "ENVIAR|" + linha.Substring(10);

            MensagemTexto mensagem =
                analisador.Analisar(protocolo);

            mensagensHistorico.Add(mensagem);
        }

        private void FinalizarHistorico()
        {
            if (historicosPendentes.Count == 0)
                return;

            string contato =
                historicosPendentes.Dequeue();

            PainelDeConversa painel =
                conversas[contato];

            painel.LimparMensagens();

            foreach (MensagemTexto mensagem
                in mensagensHistorico)
            {
                painel.AdicionarMensagem(mensagem);
            }

            mensagensHistorico.Clear();
        }

        private void timerReceber_Tick(
            object sender, EventArgs e)
        {
            if (sessao == null || !sessao.Conectado)
                return;

            timerReceber.Stop();

            try
            {
                List<string> linhas =
                    sessao.ReceberNovas();

                foreach (string linha in linhas)
                {
                    string comando =
                        analisador.ObterComando(linha);

                    switch (comando)
                    {
                        case AnalisadorDeProtocolo.LISTA:
                            AtualizarContatos(linha);
                            break;

                        case AnalisadorDeProtocolo.ENVIAR:
                            ReceberMensagem(linha);
                            break;

                        case AnalisadorDeProtocolo.HISTORICO:
                            ReceberHistorico(linha);
                            break;

                        case AnalisadorDeProtocolo.OK:
                            if (linha == "OK|HISTORICO")
                                FinalizarHistorico();
                            break;

                        case AnalisadorDeProtocolo.ERRO:
                            MessageBox.Show(
                                linha,
                                "Aviso do servidor");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erro de comunicação");
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                    timerReceber.Start();
            }
        }

        private void FormPrincipal_FormClosed(
            object sender, FormClosedEventArgs e)
        {
            timerReceber.Stop();
        }
    }
}
