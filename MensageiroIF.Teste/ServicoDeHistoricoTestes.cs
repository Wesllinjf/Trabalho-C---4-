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

        [TestMethod]
        public void AdicionarMensagem_ArquivoComTexto_ArmazenaMensagem()
        {
            ServicoDeHistorico servico = new ServicoDeHistorico(new RepositorioEmMemoria());
            MensagemArquivo arquivo = new MensagemArquivo { Remetente = "ana", Destinatario = "bruno", NomeArquivo = "trabalho.pdf", Corpo = "Segue o trabalho." };
            servico.AdicionarMensagem(arquivo);
            Assert.AreEqual(1, servico.Resumo());
            MensagemArquivo recuperado = (MensagemArquivo)servico.ObterHistorico()[0];
            Assert.AreEqual("trabalho.pdf", recuperado.NomeArquivo);
            Assert.AreEqual("Segue o trabalho.", recuperado.Corpo);
        }
        [TestMethod]
        public void AdicionarMensagem_ArquivoSemTexto_ArmazenaMensagem()
        {
            ServicoDeHistorico servico = new ServicoDeHistorico(new RepositorioEmMemoria());
            MensagemArquivo arquivo = new MensagemArquivo { Remetente = "ana", Destinatario = "bruno", NomeArquivo = "relatorio.pdf", Corpo = string.Empty };
            servico.AdicionarMensagem(arquivo);
            Assert.AreEqual(1, servico.Resumo());
            MensagemArquivo recuperado = (MensagemArquivo)servico.ObterHistorico()[0];
            Assert.AreEqual("relatorio.pdf", recuperado.NomeArquivo);
            Assert.AreEqual(string.Empty, recuperado.Corpo);
        }
        [TestMethod]
        public void AdicionarMensagem_ArquivoSemNome_LancaExcecao()
        {
            ServicoDeHistorico servico = new ServicoDeHistorico(new RepositorioEmMemoria());
            MensagemArquivo arquivo = new MensagemArquivo { Remetente = "ana", Destinatario = "bruno", NomeArquivo = string.Empty, Corpo = "Segue o arquivo." };
            try { servico.AdicionarMensagem(arquivo); Assert.Fail("O nome do arquivo deveria ser obrigatorio."); }
            catch (ProtocoloInvalidoException) { }
            Assert.AreEqual(0, servico.Resumo());
        }
        [TestMethod]
        public void AdicionarMensagem_ArquivoComNomeInvalido_LancaExcecao()
        {
            ServicoDeHistorico servico = new ServicoDeHistorico(new RepositorioEmMemoria());
            MensagemArquivo arquivo = new MensagemArquivo { Remetente = "ana", Destinatario = "bruno", NomeArquivo = "arquivo|teste.pdf", Corpo = string.Empty };
            try { servico.AdicionarMensagem(arquivo); Assert.Fail("O nome do arquivo deveria ser rejeitado."); }
            catch (ProtocoloInvalidoException) { }
            Assert.AreEqual(0, servico.Resumo());
        }
        [TestMethod]
        public void AdicionarMensagem_AvisoValido_ArmazenaMensagem()
        {
            ServicoDeHistorico servico = new ServicoDeHistorico(new RepositorioEmMemoria());
            MensageiroIF.Dominio.MensagemSistema aviso = new MensageiroIF.Dominio.MensagemSistema { Remetente = "servidor", Prioridade = 1, Corpo = "ana entrou no mensageiro." };
            servico.AdicionarMensagem(aviso);
            Assert.AreEqual(1, servico.Resumo());
            MensageiroIF.Dominio.MensagemSistema recuperado = (MensageiroIF.Dominio.MensagemSistema)servico.ObterHistorico()[0];
            Assert.AreEqual("servidor", recuperado.Remetente);
            Assert.AreEqual(1, recuperado.Prioridade);
            Assert.AreEqual("ana entrou no mensageiro.", recuperado.Corpo);
        }
        [TestMethod]
        public void AdicionarMensagem_AvisoComPrioridadeInvalida_LancaExcecao()
        {
            ServicoDeHistorico servico = new ServicoDeHistorico(new RepositorioEmMemoria());
            MensageiroIF.Dominio.MensagemSistema aviso = new MensageiroIF.Dominio.MensagemSistema { Remetente = "servidor", Prioridade = 0, Corpo = "Aviso de teste." };
            try { servico.AdicionarMensagem(aviso); Assert.Fail("A prioridade deveria ser maior ou igual a 1."); }
            catch (ProtocoloInvalidoException) { }
            Assert.AreEqual(0, servico.Resumo());
        }
        [TestMethod]
        public void ObterHistorico_TresTiposDeMensagem_RecuperaTodos()
        {
            ServicoDeHistorico servico = new ServicoDeHistorico(new RepositorioEmMemoria());
            MensagemTexto texto = new MensagemTexto { Remetente = "ana", Destinatario = "bruno", Corpo = "Bom dia." };
            MensagemArquivo arquivo = new MensagemArquivo { Remetente = "ana", Destinatario = "bruno", NomeArquivo = "trabalho.pdf", Corpo = string.Empty };
            MensageiroIF.Dominio.MensagemSistema aviso = new MensageiroIF.Dominio.MensagemSistema { Remetente = "servidor", Prioridade = 1, Corpo = "bruno entrou no mensageiro." };
            servico.AdicionarMensagem(texto);
            servico.AdicionarMensagem(arquivo);
            servico.AdicionarMensagem(aviso);
            var mensagens = servico.ObterHistorico();
            Assert.AreEqual(3, mensagens.Count);
            Assert.IsTrue(mensagens[0] is MensagemTexto);
            Assert.IsTrue(mensagens[1] is MensagemArquivo);
            Assert.IsTrue(mensagens[2] is MensageiroIF.Dominio.MensagemSistema);
        }
    }
}
