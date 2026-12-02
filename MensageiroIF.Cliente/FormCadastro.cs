
using System;
using System.Windows.Forms;
using MensageiroIF.Servico;
using MensageiroIF.Infraestrutura;

namespace MensageiroIF.Cliente
{
    public partial class FormCadastro : Form
    {
        public SessaoDeCliente Sessao { get; private set; }

        private bool entrando;

        public FormCadastro()
        {
            InitializeComponent();

            btnCadastrar.Click += btnCadastrar_Click;
            FormClosing += FormCadastro_FormClosing;
        }

        private void FormCadastro_Load(object sender, EventArgs e)
        {
            Text = "Mensageiro IF - Login";

            grpDados.Text = "Identificacao do usuario";
            btnCadastrar.Text = "Entrar";

            lblNome.Visible = false;
            txtNome.Visible = false;
            lstUsuarios.Visible = false;

            AcceptButton = btnCadastrar;

            txtApelido.Focus();
        }

        private void grpDados_Enter(object sender, EventArgs e)
        {
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            string apelido = txtApelido.Text.Trim();

            if (string.IsNullOrWhiteSpace(apelido))
            {
                MessageBox.Show("Digite seu apelido.");
                txtApelido.Focus();
                return;
            }

            entrando = true;

            btnCadastrar.Enabled = false;
            txtApelido.Enabled = false;

            try
            {
                Sessao = new SessaoDeCliente(
                    new CanalArquivo());

                bool sucesso = Sessao.Entrar(
                    apelido, Application.DoEvents);

                if (sucesso)
                {
                    entrando = false;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    string erro = Sessao.UltimoErro;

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
                MessageBox.Show(
                    ex.Message,
                    "Erro de comunicacao");
            }
            finally
            {
                entrando = false;
                btnCadastrar.Enabled = true;
                txtApelido.Enabled = true;
            }
        }

        private void FormCadastro_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            if (entrando)
                e.Cancel = true;
        }
    }
}
