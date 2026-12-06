
using System;
using System.IO;
using System.Windows.Forms;
using MensageiroIF.Dominio;

namespace MensageiroIF.Cliente
{
    // Componente gráfico responsável pela exibição
    // e interação com uma conversa individual.
    public partial class PainelDeConversa : UserControl
    {
        // Identifica o contato relacionado à conversa.
        public string NomeDoContato { get; set; }

        // Armazena o nome do arquivo selecionado para envio.
        private string nomeArquivoSelecionado = string.Empty;

        // Eventos utilizados para comunicar as ações
        // do usuário ao formulário principal.
        public event Action<string> EnviarSolicitado;
        public event Action<string, string> ArquivoSolicitado;
        public event Action<string> FecharSolicitado;

        // Inicializa os componentes gráficos e seus eventos.
        public PainelDeConversa()
        {
            InitializeComponent();

            ConfigurarGrade();

            // Evita possíveis associações duplicadas dos eventos.
            btnEnviar.Click -= btnEnviar_Click;
            btnEnviar.Click += btnEnviar_Click;

            btnAnexar.Click -= btnAnexar_Click;
            btnAnexar.Click += btnAnexar_Click;

            btnFechar.Click -= btnFechar_Click;
            btnFechar.Click += btnFechar_Click;

            // Inicializa o painel sem arquivos selecionados.
            LimparAnexo();
        }

        // Configura a tabela utilizada para exibir as mensagens.
        private void ConfigurarGrade()
        {
            // Impede alterações manuais nas mensagens exibidas.
            dgvMensagens.ReadOnly = true;
            dgvMensagens.AllowUserToAddRows = false;
            dgvMensagens.AllowUserToDeleteRows = false;
            dgvMensagens.RowHeadersVisible = false;

            // Ajusta as colunas ao espaço disponível.
            dgvMensagens.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvMensagens.Columns.Clear();

            // Define as informações exibidas em cada mensagem.
            dgvMensagens.Columns.Add("Horario", "Horário");
            dgvMensagens.Columns.Add("Remetente", "Remetente");
            dgvMensagens.Columns.Add("Mensagem", "Mensagem");

            // Distribui proporcionalmente a largura das colunas.
            dgvMensagens.Columns[0].FillWeight = 15;
            dgvMensagens.Columns[1].FillWeight = 20;
            dgvMensagens.Columns[2].FillWeight = 65;

            // Permite a quebra visual de linhas e ajusta
            // a altura das células ao conteúdo exibido.
            dgvMensagens.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvMensagens.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            // Limita a digitação a 250 caracteres.
            txtMensagem.MaxLength = 250;
        }

        // Permite selecionar ou remover um arquivo.
        private void btnAnexar_Click(object sender, EventArgs e)
        {
            // Remove o anexo caso já exista um selecionado.
            if (!string.IsNullOrEmpty(nomeArquivoSelecionado))
            {
                LimparAnexo();
                return;
            }

            // Abre a janela de seleção de arquivos.
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Recupera somente o nome do arquivo,
                // sem armazenar seu caminho completo.
                nomeArquivoSelecionado =
                    Path.GetFileName(openFileDialog1.FileName);

                // Atualiza os componentes visuais do anexo.
                lblAnexo.Text = nomeArquivoSelecionado;
                btnAnexar.Text = "REMOVER ANEXO";

                txtMensagem.Focus();
            }
        }

        // Solicita o envio de uma mensagem de texto ou com anexo.
        private void btnEnviar_Click(object sender, EventArgs e)
        {
            string texto = txtMensagem.Text.Trim();

            // Impede o envio quando não existe texto nem anexo.
            // Permite enviar um anexo sem conteúdo textual.
            if (string.IsNullOrWhiteSpace(texto) &&
                string.IsNullOrEmpty(nomeArquivoSelecionado))
                return;

            // Dispara o evento correspondente ao tipo de mensagem.
            if (string.IsNullOrEmpty(nomeArquivoSelecionado))
                EnviarSolicitado?.Invoke(texto);
            else
                ArquivoSolicitado?.Invoke(
                    texto, nomeArquivoSelecionado);
        }

        // Solicita ao formulário principal
        // o fechamento da conversa atual.
        private void btnFechar_Click(object sender, EventArgs e)
        {
            FecharSolicitado?.Invoke(NomeDoContato);
        }

        // Adiciona uma mensagem à tabela da conversa.
        // Recebe a classe base Mensagem, permitindo
        // trabalhar com diferentes tipos de mensagem.
        public void AdicionarMensagem(Mensagem mensagem)
        {
            string conteudo = mensagem.Corpo;

            // Verifica se a mensagem possui um anexo.
            if (mensagem is MensagemArquivo arquivo)
            {
                string anexo =
                    "[ANEXO: " + arquivo.NomeArquivo + "]";

                // Exibe somente o anexo quando não existe texto.
                if (string.IsNullOrWhiteSpace(mensagem.Corpo))
                    conteudo = anexo;
                else
                    // Separa visualmente o texto do nome do arquivo.
                    conteudo =
                        mensagem.Corpo +
                        Environment.NewLine + anexo;
            }

            // Adiciona o horário, o remetente e o conteúdo à tabela.
            dgvMensagens.Rows.Add(
                mensagem.Data.ToString("HH:mm"),
                mensagem.Remetente,
                conteudo);

            // Posiciona a tabela na mensagem mais recente.
            dgvMensagens.FirstDisplayedScrollingRowIndex =
                dgvMensagens.Rows.Count - 1;
        }

        // Limpa o campo de digitação e o anexo selecionado.
        public void LimparTexto()
        {
            txtMensagem.Clear();

            LimparAnexo();

            txtMensagem.Focus();
        }

        // Remove a seleção do arquivo
        // e restaura o estado inicial dos componentes.
        private void LimparAnexo()
        {
            nomeArquivoSelecionado = string.Empty;

            lblAnexo.Text = "Nenhum anexo selecionado";

            btnAnexar.Text = "ANEXAR ARQUIVO";
        }

        // Limpa as mensagens exibidas na tabela.
        // Não exclui o histórico armazenado pelo servidor.
        public void LimparMensagens()
        {
            dgvMensagens.Rows.Clear();
        }

        // Eventos mantidos para preservar
        // as possíveis associações do Designer.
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

        private void openFileDialog1_FileOk(
            object sender,
            System.ComponentModel.CancelEventArgs e)
        {
        }
    }
}
