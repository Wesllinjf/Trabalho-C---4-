
using System;
using System.Windows.Forms;

namespace MensageiroIF.Cliente
{
    public partial class PainelDeContato : UserControl
    {
        public event Action<string> FalarSolicitado;

        public PainelDeContato()
        {
            InitializeComponent();

            btnFalar.Click -= btnFalar_Click;
            btnFalar.Click += btnFalar_Click;
        }

        public string NomeDoContato
        {
            get { return lblNome.Text; }
            set { lblNome.Text = value; }
        }

        private void btnFalar_Click(object sender, EventArgs e)
        {
            FalarSolicitado?.Invoke(NomeDoContato);
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void CONTATO_Click(object sender, EventArgs e)
        {
        }
    }
}
