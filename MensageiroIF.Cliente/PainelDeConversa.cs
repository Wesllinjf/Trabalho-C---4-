using System.IO;
using System;
using System.Windows.Forms;
using MensageiroIF.Dominio;

namespace MensageiroIF.Cliente
{
    public partial class PainelDeConversa : UserControl
    {
        public string NomeDoContato { get; set; }

        private string nomeArquivoSelecionado =
            string.Empty;


        public event Action<string> EnviarSolicitado;

        public event Action<string, string> ArquivoSolicitado;

        public event Action<string> FecharSolicitado;


        public PainelDeConversa()
        {
            InitializeComponent();

            ConfigurarGrade();

            btnEnviar.Click -= btnEnviar_Click;
            btnEnviar.Click += btnEnviar_Click;

            btnAnexar.Click -= btnAnexar_Click;
            btnAnexar.Click += btnAnexar_Click;

            btnFechar.Click -= btnFechar_Click;
            btnFechar.Click += btnFechar_Click;

            LimparAnexo();
        }

        private void ConfigurarGrade()
        {
            dgvMensagens.ReadOnly = true;
            dgvMensagens.AllowUserToAddRows = false;
            dgvMensagens.AllowUserToDeleteRows = false;
            dgvMensagens.RowHeadersVisible = false;

            dgvMensagens.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvMensagens.Columns.Clear();

            dgvMensagens.Columns.Add(
                "Horario", "Horário");

            dgvMensagens.Columns.Add(
                "Remetente", "Remetente");

            dgvMensagens.Columns.Add(
                "Mensagem", "Mensagem");

            dgvMensagens.Columns[0].FillWeight = 15;
            dgvMensagens.Columns[1].FillWeight = 20;
            dgvMensagens.Columns[2].FillWeight = 65;

            dgvMensagens.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvMensagens.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            txtMensagem.MaxLength = 250;
        }

        private void btnAnexar_Click(
           object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(
                nomeArquivoSelecionado))
            {
                LimparAnexo();

                return;
            }

            if (openFileDialog1.ShowDialog() ==
                DialogResult.OK)
            {
                nomeArquivoSelecionado =
                    Path.GetFileName(
                        openFileDialog1.FileName);

                lblAnexo.Text =
                    nomeArquivoSelecionado;

                btnAnexar.Text = "REMOVER ANEXO";

                txtMensagem.Focus();
            }
        

        }




        private void btnEnviar_Click(
            object sender, EventArgs e)
        {
            string texto = txtMensagem.Text.Trim();

            if (string.IsNullOrWhiteSpace(texto))
            { 
                return;
            }

            if (string.IsNullOrEmpty(
               nomeArquivoSelecionado))
            {
                EnviarSolicitado?.Invoke(texto);
            }

            else
            {
                ArquivoSolicitado?.Invoke(
                    texto,
                    nomeArquivoSelecionado);
            }
        }

        private void btnFechar_Click(
            object sender, EventArgs e)
        {
            FecharSolicitado?.Invoke(NomeDoContato);
        }

        public void AdicionarMensagem(
            Mensagem mensagem)
        {

            string conteudo = mensagem.Corpo;

            if (mensagem is MensagemArquivo arquivo)
            {
                conteudo =
                    mensagem.Corpo +
                    Environment.NewLine +
                    "[ANEXO: " +
                    arquivo.NomeArquivo + "]";
            }

            dgvMensagens.Rows.Add(
                mensagem.Data.ToString("HH:mm"),
                mensagem.Remetente,
                conteudo);

            dgvMensagens.FirstDisplayedScrollingRowIndex =
                dgvMensagens.Rows.Count - 1;
        }

        public void LimparTexto()
        {
            txtMensagem.Clear();

            LimparAnexo();

            txtMensagem.Focus();
        }

        private void LimparAnexo()
        {
            nomeArquivoSelecionado = string.Empty;

            lblAnexo.Text =
                "Nenhum anexo selecionado";

            btnAnexar.Text = "ANEXAR ARQUIVO";
        }

        public void LimparMensagens()
        {
            dgvMensagens.Rows.Clear();
        }

        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }
}
