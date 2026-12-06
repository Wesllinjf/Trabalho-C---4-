
using System;
using System.Windows.Forms;

namespace MensageiroIF.Cliente
{
    // Classe responsável pela inicialização da aplicação cliente.
    internal static class Program
    {
        // Define o modelo de execução utilizado pelo Windows Forms.
        [STAThread]
        static void Main(string[] args)
        {
            // Habilita os estilos visuais do sistema operacional.
            Application.EnableVisualStyles();

            // Define o modo padrão de renderização dos textos.
            Application.SetCompatibleTextRenderingDefault(false);

            // Cria a interface de login e garante
            // a liberação de seus recursos após a utilização.
            using (FormCadastro cadastro = new FormCadastro())
            {
                // Abre a tela principal somente quando
                // o login é realizado com sucesso.
                if (cadastro.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Inicia a tela principal utilizando
                        // a sessão criada durante o login.
                        Application.Run(
                            new FormPrincipal(cadastro.Sessao));
                    }
                    finally
                    {
                        // Garante a tentativa de desconexão
                        // após o encerramento da aplicação.
                        try
                        {
                            cadastro.Sessao.Sair();
                        }
                        catch (Exception ex)
                        {
                            // Informa ao usuário caso ocorra
                            // algum erro durante a desconexão.
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
            }
        }
    }
}
