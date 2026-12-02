
using System;
using System.Windows.Forms;
using MensageiroIF.Dominio;

namespace MensageiroIF.Cliente
{
    public partial class PainelDeConversa : UserControl
    {
        public string NomeDoContato { get; set; }

        public event Action<string> EnviarSolicitado;

        public PainelDeConversa()
        {
            InitializeComponent();

            ConfigurarGrade();

            btnEnviar.Click -= btnEnviar_Click;
            btnEnviar.Click += btnEnviar_Click;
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

            dgvMensagens.Columns[0].FillWeight = 20;
            dgvMensagens.Columns[1].FillWeight = 25;
            dgvMensagens.Columns[2].FillWeight = 55;

            txtMensagem.MaxLength = 250;
        }

        private void btnEnviar_Click(
            object sender, EventArgs e)
        {
            string texto = txtMensagem.Text.Trim();

            if (string.IsNullOrWhiteSpace(texto))
                return;

            EnviarSolicitado?.Invoke(texto);
        }

        public void AdicionarMensagem(
            MensagemTexto mensagem)
        {
            dgvMensagens.Rows.Add(
                mensagem.Data.ToString("HH:mm"),
                mensagem.Remetente,
                mensagem.Corpo);

            dgvMensagens.FirstDisplayedScrollingRowIndex =
                dgvMensagens.Rows.Count - 1;
        }

        public void LimparTexto()
        {
            txtMensagem.Clear();
            txtMensagem.Focus();
        }

        public void LimparMensagens()
        {
            dgvMensagens.Rows.Clear();
        }

        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
