
using System;
using System.Windows.Forms;
using MensageiroIF.Servico;
using MensageiroIF.Infraestrutura;

namespace MensageiroIF.Cliente
{
    // Formulário responsável pela identificação
    // e conexão do usuário ao mensageiro.
    public partial class FormCadastro : Form
    {
        // Armazena a sessão criada durante o login.
        public SessaoDeCliente Sessao { get; private set; }

        // Controla se existe uma tentativa de login em andamento.
        private bool entrando;

        // Inicializa os componentes gráficos e associa os eventos.
        public FormCadastro()
        {
            InitializeComponent();

            btnCadastrar.Click += btnCadastrar_Click;
            FormClosing += FormCadastro_FormClosing;
        }

        // Configura os componentes da tela de login.
        private void FormCadastro_Load(object sender, EventArgs e)
        {
            Text = "Mensageiro IF - Login";

            grpDados.Text = "Identificacao do usuario";
            btnCadastrar.Text = "Entrar";

            // Oculta componentes antigos que não são
            // necessários para o funcionamento atual.
            lblNome.Visible = false;
            txtNome.Visible = false;
            lstUsuarios.Visible = false;

            // Permite realizar o login pressionando Enter.
            AcceptButton = btnCadastrar;

            // Posiciona o cursor no campo de apelido.
            txtApelido.Focus();
        }

        // Evento associado ao componente grpDados.
        // Mantido para preservar a configuração do formulário.
        private void grpDados_Enter(object sender, EventArgs e)
        {
        }

        // Executa o processo de login ao clicar no botão Entrar.
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            // Recupera o apelido informado pelo usuário.
            string apelido = txtApelido.Text.Trim();

            // Impede tentativas de login com apelido vazio.
            if (string.IsNullOrWhiteSpace(apelido))
            {
                MessageBox.Show("Digite seu apelido.");
                txtApelido.Focus();
                return;
            }

            entrando = true;

            // Desabilita os componentes durante a tentativa
            // de conexão para evitar novas interações.
            btnCadastrar.Enabled = false;
            txtApelido.Enabled = false;

            try
            {
                // Cria uma sessão utilizando o canal
                // de comunicação por arquivos.
                Sessao = new SessaoDeCliente(
                    new CanalArquivo());

                // Solicita a conexão ao servidor.
                // Application.DoEvents permite processar eventos
                // da interface enquanto aguarda a resposta.
                bool sucesso = Sessao.Entrar(
                    apelido, Application.DoEvents);

                if (sucesso)
                {
                    // Confirma o login e encerra o formulário.
                    // O resultado OK permite abrir a tela principal.
                    entrando = false;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    // Recupera a descrição do erro de login.
                    string erro = Sessao.UltimoErro;

                    // Converte o código de erro do protocolo
                    // em uma mensagem compreensível ao usuário.
                    if (erro == "ERRO|APELIDO_EM_USO")
                    {
                        erro = "Este apelido ja esta em uso.";
                    }

                    MessageBox.Show(
                        erro,
                        "Erro no login",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // Apresenta possíveis erros de comunicação.
                MessageBox.Show(
                    ex.Message,
                    "Erro de comunicacao");
            }
            finally
            {
                // Restaura o estado dos componentes,
                // independentemente do resultado da tentativa.
                entrando = false;
                btnCadastrar.Enabled = true;
                txtApelido.Enabled = true;
            }
        }

        // Impede o fechamento do formulário enquanto
        // uma tentativa de login estiver em andamento.
        private void FormCadastro_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            if (entrando)
                e.Cancel = true;
        }
    }
}
