
using System;
using System.Windows.Forms;

namespace MensageiroIF.Cliente
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (FormCadastro cadastro = new FormCadastro())
            {
                if (cadastro.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Application.Run(
                            new FormPrincipal(cadastro.Sessao));
                    }
                    finally
                    {
                        try
                        {
                            cadastro.Sessao.Sair();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
            }
        }
    }
}
