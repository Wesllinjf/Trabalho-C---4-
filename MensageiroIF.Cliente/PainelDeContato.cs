
using System;
using System.Windows.Forms;

namespace MensageiroIF.Cliente
{
    // Componente gráfico responsável pela representação
    // de um contato na lista de usuários online.
    public partial class PainelDeContato : UserControl
    {
        // Evento que informa ao formulário principal
        // que uma conversa foi solicitada.
        public event Action<string> FalarSolicitado;

        // Inicializa os componentes gráficos e associa
        // o evento de clique do botão Falar.
        public PainelDeContato()
        {
            InitializeComponent();

            // Evita uma possível associação duplicada do evento.
            btnFalar.Click -= btnFalar_Click;
            btnFalar.Click += btnFalar_Click;
        }

        // Permite consultar e alterar o nome do contato
        // exibido no componente gráfico.
        public string NomeDoContato
        {
            get { return lblNome.Text; }
            set { lblNome.Text = value; }
        }

        // Solicita a abertura de uma conversa com o contato.
        private void btnFalar_Click(object sender, EventArgs e)
        {
            // Dispara o evento somente se houver um assinante,
            // encaminhando o nome do contato selecionado.
            FalarSolicitado?.Invoke(NomeDoContato);
        }

        // Eventos mantidos para preservar
        // as possíveis associações do Designer.
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void CONTATO_Click(object sender, EventArgs e)
        {
        }
    }
}
