
using MensageiroIF.Dominio;
using MensageiroIF.Infraestrutura;
using MensageiroIF.Servico;
using MensageiroIF.Excecoes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MensageiroIF.Teste
{
    [TestClass]
    public class ServicoDeHistoricoTestes
    {
        [TestMethod]
        public void Registrar_MensagemValida_ArmazenaMensagem()
        {
            // Preparar
            RepositorioEmMemoria repositorio =
                new RepositorioEmMemoria();

            ServicoDeHistorico servico =
                new ServicoDeHistorico(repositorio);

            Usuario autor = new Usuario("ana");

            // Agir
            servico.Registrar("Bom dia", autor, "bruno");

            // Conferir
            Assert.AreEqual(1, servico.Resumo());

            MensagemTexto mensagem =
                (MensagemTexto)servico.ObterHistorico()[0];

            Assert.AreEqual("ana", mensagem.Remetente);
            Assert.AreEqual("bruno", mensagem.Destinatario);
            Assert.AreEqual("Bom dia", mensagem.Corpo);
        }

        [TestMethod]
        public void AdicionarMensagem_MensagemValida_ChamaRepositorio()
        {
            // Preparar
            RepositorioFalso repositorio =
                new RepositorioFalso();

            ServicoDeHistorico servico =
                new ServicoDeHistorico(repositorio);

            MensagemTexto mensagem = new MensagemTexto
            {
                Remetente = "ana",
                Destinatario = "bruno",
                Corpo = "Ola"
            };

            // Agir
            servico.AdicionarMensagem(mensagem);

            // Conferir
            Assert.AreEqual(1, repositorio.ContadorChamadas);
        }

        [TestMethod]
        public void Registrar_MensagemVazia_LancaExcecao()
        {
            // Preparar
            RepositorioEmMemoria repositorio =
                new RepositorioEmMemoria();

            ServicoDeHistorico servico =
                new ServicoDeHistorico(repositorio);

            Usuario autor = new Usuario("ana");

            // Agir
            try
            {
                servico.Registrar("", autor, "bruno");

                Assert.Fail("Era esperada uma excecao.");
            }
            catch (ProtocoloInvalidoException)
            {
                // Excecao esperada.
            }

            // Conferir
            Assert.AreEqual(0, servico.Resumo());
        }

        [TestMethod]
        public void Registrar_MensagemAcimaDoLimite_LancaExcecao()
        {
            // Preparar
            RepositorioEmMemoria repositorio =
                new RepositorioEmMemoria();

            ServicoDeHistorico servico =
                new ServicoDeHistorico(repositorio);

            Usuario autor = new Usuario("ana");

            string texto = new string('A', 251);

            // Agir
            try
            {
                servico.Registrar(texto, autor, "bruno");

                Assert.Fail("Era esperada uma excecao.");
            }
            catch (ProtocoloInvalidoException)
            {
                // Excecao esperada.
            }

            // Conferir
            Assert.AreEqual(0, servico.Resumo());
        }
    }
}
