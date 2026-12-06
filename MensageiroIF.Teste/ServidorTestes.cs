using System.Linq;
using MensageiroIF.Dominio;
using System.Collections.Generic;
using MensageiroIF.Infraestrutura;
using MensageiroIF.Servico;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MensageiroIF.Teste
{
    [TestClass]
    public class ServidorTestes
    {
        private CanalFalso canal;
        private ServicoDeHistorico historico;

        private MensageiroIF.Servico.Servidor servidor;

        private void PrepararServidor()
        {
            canal = new CanalFalso();

            RepositorioEmMemoria repositorio =
                new RepositorioEmMemoria();

            historico =
                new ServicoDeHistorico(repositorio);

            servidor =
                new MensageiroIF.Servico.Servidor(
                    canal, historico);
        }

        private void EnviarComando(string linha)
        {
            canal.Enviar("servidor", linha);

            servidor.ProcessarPendentes();
        }

        [TestMethod]
        public void Login_ApelidoDuplicado_RecusaEntrada()
        {
            // Preparar
            PrepararServidor();

            EnviarComando("LOGIN|ana");

            canal.ReceberNovas("ana");

            // Agir
            EnviarComando("LOGIN|ana");

            List<string> respostas =
                canal.ReceberNovas("ana");

            // Conferir
            Assert.IsTrue(
                respostas.Contains("ERRO|APELIDO_EM_USO"));
        }

        [TestMethod]
        public void Enviar_MensagemValida_EntregaAoDestinatario()
        {
            // Preparar
            PrepararServidor();

            EnviarComando("LOGIN|ana");
            EnviarComando("LOGIN|bruno");
            EnviarComando("LOGIN|carlos");

            canal.ReceberNovas("ana");
            canal.ReceberNovas("bruno");
            canal.ReceberNovas("carlos");

            string mensagem =
                "ENVIAR|ana|bruno|2026-10-20T14:32|Ola";

            // Agir
            EnviarComando(mensagem);

            List<string> recebidas =
                canal.ReceberNovas("bruno");

            List<string> respostas =
                canal.ReceberNovas("ana");

            // Conferir
            Assert.IsTrue(recebidas.Contains(mensagem));

            Assert.IsTrue(
                respostas.Contains("OK|ENVIAR"));

            Assert.AreEqual(
                0, canal.ReceberNovas("carlos").Count);

            Assert.AreEqual(1, historico.ObterHistorico().OfType<MensagemTexto>().Count());
        }

        [TestMethod]
        public void Enviar_DestinatarioOffline_RecusaMensagem()
        {
            // Preparar
            PrepararServidor();

            EnviarComando("LOGIN|ana");

            canal.ReceberNovas("ana");

            // Agir
            EnviarComando(
                "ENVIAR|ana|bruno|2026-10-20T14:32|Ola");

            List<string> respostas =
                canal.ReceberNovas("ana");

            // Conferir
            Assert.IsTrue(
                respostas.Contains(
                    "ERRO|DESTINATARIO_OFFLINE"));

            Assert.AreEqual(0, historico.ObterHistorico().OfType<MensagemTexto>().Count());
        }

        [TestMethod]
        public void Enviar_UsuarioNaoConectado_RecusaMensagem()
        {
            // Preparar
            PrepararServidor();

            EnviarComando("LOGIN|bruno");

            canal.ReceberNovas("bruno");

            // Agir
            EnviarComando(
                "ENVIAR|ana|bruno|2026-10-20T14:32|Ola");

            List<string> respostas =
                canal.ReceberNovas("ana");

            // Conferir
            Assert.IsTrue(
                respostas.Contains("ERRO|NAO_CONECTADO"));

            Assert.AreEqual(
                0, canal.ReceberNovas("bruno").Count);

            Assert.AreEqual(0, historico.ObterHistorico().OfType<MensagemTexto>().Count());
        }

        [TestMethod]
        public void Historico_ConversaSolicitada_DevolveMensagensCorretas()
        {
            // Preparar
            PrepararServidor();

            EnviarComando("LOGIN|ana");
            EnviarComando("LOGIN|bruno");
            EnviarComando("LOGIN|carlos");

            EnviarComando(
                "ENVIAR|ana|bruno|2026-10-20T14:32|Ola");

            EnviarComando(
                "ENVIAR|bruno|ana|2026-10-20T14:33|Tudo bem?");

            EnviarComando(
                "ENVIAR|carlos|bruno|2026-10-20T14:34|Bom dia");

            canal.ReceberNovas("ana");

            // Agir
            EnviarComando("HISTORICO|ana|bruno");

            List<string> respostas =
                canal.ReceberNovas("ana");

            // Conferir
            Assert.AreEqual(3, respostas.Count);

            Assert.AreEqual(
                "HISTORICO|ana|bruno|2026-10-20T14:32|Ola",
                respostas[0]);

            Assert.AreEqual(
                "HISTORICO|bruno|ana|2026-10-20T14:33|Tudo bem?",
                respostas[1]);

            Assert.AreEqual(
                "OK|HISTORICO",
                respostas[2]);
        }

        [TestMethod]
        public void EnviarArquivo_ComTexto_EntregaAoDestinatario()
        {
            PrepararServidor();
            EnviarComando("LOGIN|ana"); EnviarComando("LOGIN|bruno"); EnviarComando("LOGIN|carlos");
            canal.ReceberNovas("ana"); canal.ReceberNovas("bruno"); canal.ReceberNovas("carlos");
            string mensagem = "ARQUIVO|ana|bruno|2026-12-06T00:30|trabalho.pdf|Segue o trabalho.";
            EnviarComando(mensagem);
            Assert.IsTrue(canal.ReceberNovas("bruno").Contains(mensagem));
            Assert.IsTrue(canal.ReceberNovas("ana").Contains("OK|ARQUIVO"));
            Assert.AreEqual(0, canal.ReceberNovas("carlos").Count);
            Assert.AreEqual(1, historico.ObterHistorico().OfType<MensagemArquivo>().Count());
        }
        [TestMethod]
        public void EnviarArquivo_SemTexto_EntregaAoDestinatario()
        {
            PrepararServidor();
            EnviarComando("LOGIN|ana"); EnviarComando("LOGIN|bruno");
            canal.ReceberNovas("ana"); canal.ReceberNovas("bruno");
            string mensagem = "ARQUIVO|ana|bruno|2026-12-06T00:30|relatorio.pdf|";
            EnviarComando(mensagem);
            Assert.IsTrue(canal.ReceberNovas("bruno").Contains(mensagem));
            Assert.IsTrue(canal.ReceberNovas("ana").Contains("OK|ARQUIVO"));
            List<MensagemArquivo> arquivos = historico.ObterHistorico().OfType<MensagemArquivo>().ToList();
            Assert.AreEqual(1, arquivos.Count);
            Assert.AreEqual("relatorio.pdf", arquivos[0].NomeArquivo);
            Assert.AreEqual(string.Empty, arquivos[0].Corpo);
        }
        [TestMethod]
        public void EnviarArquivo_DestinatarioOffline_RecusaEnvio()
        {
            PrepararServidor(); EnviarComando("LOGIN|ana"); canal.ReceberNovas("ana");
            EnviarComando("ARQUIVO|ana|bruno|2026-12-06T00:30|trabalho.pdf|");
            Assert.IsTrue(canal.ReceberNovas("ana").Contains("ERRO|DESTINATARIO_OFFLINE"));
            Assert.AreEqual(0, canal.ReceberNovas("bruno").Count);
            Assert.AreEqual(0, historico.ObterHistorico().OfType<MensagemArquivo>().Count());
        }
        [TestMethod]
        public void Historico_ConversaComAnexos_DevolveMensagensCorretas()
        {
            PrepararServidor();
            EnviarComando("LOGIN|ana"); EnviarComando("LOGIN|bruno"); EnviarComando("LOGIN|carlos");
            EnviarComando("ENVIAR|ana|bruno|2026-12-06T00:30|Ola");
            EnviarComando("ARQUIVO|ana|bruno|2026-12-06T00:31|trabalho.pdf|");
            EnviarComando("ARQUIVO|bruno|ana|2026-12-06T00:32|resposta.pdf|Segue a resposta.");
            EnviarComando("ARQUIVO|carlos|bruno|2026-12-06T00:33|outro.pdf|");
            canal.ReceberNovas("ana");
            EnviarComando("HISTORICO|ana|bruno");
            List<string> respostas = canal.ReceberNovas("ana");
            Assert.AreEqual(4, respostas.Count);
            Assert.AreEqual("HISTORICO|ana|bruno|2026-12-06T00:30|Ola", respostas[0]);
            Assert.AreEqual("HISTORICO_ARQUIVO|ana|bruno|2026-12-06T00:31|trabalho.pdf|", respostas[1]);
            Assert.AreEqual("HISTORICO_ARQUIVO|bruno|ana|2026-12-06T00:32|resposta.pdf|Segue a resposta.", respostas[2]);
            Assert.AreEqual("OK|HISTORICO", respostas[3]);
        }
        [TestMethod]
        public void Login_NovoUsuario_EnviaAvisoDeEntrada()
        {
            PrepararServidor(); EnviarComando("LOGIN|ana"); canal.ReceberNovas("ana");
            EnviarComando("LOGIN|bruno");
            List<string> respostas = canal.ReceberNovas("ana");
            Assert.IsTrue(respostas.Contains("LISTA|ana|bruno"));
            string linha = respostas.FirstOrDefault(r => r.StartsWith("SISTEMA|"));
            Assert.IsNotNull(linha);
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            MensageiroIF.Dominio.MensagemSistema aviso = analisador.AnalisarAviso(linha);
            Assert.AreEqual("servidor", aviso.Remetente);
            Assert.AreEqual("bruno entrou no mensageiro.", aviso.Corpo);
            Assert.AreEqual(1, aviso.Prioridade);
            Assert.IsTrue(historico.ObterHistorico().OfType<MensageiroIF.Dominio.MensagemSistema>().Any(m => m.Corpo == "bruno entrou no mensageiro."));
        }
        [TestMethod]
        public void Sair_UsuarioConectado_EnviaAvisoDeSaida()
        {
            PrepararServidor(); EnviarComando("LOGIN|ana"); EnviarComando("LOGIN|bruno");
            canal.ReceberNovas("ana"); canal.ReceberNovas("bruno");
            EnviarComando("SAIR|bruno");
            List<string> respostas = canal.ReceberNovas("ana");
            Assert.IsTrue(respostas.Contains("LISTA|ana"));
            string linha = respostas.FirstOrDefault(r => r.StartsWith("SISTEMA|"));
            Assert.IsNotNull(linha);
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            MensageiroIF.Dominio.MensagemSistema aviso = analisador.AnalisarAviso(linha);
            Assert.AreEqual("bruno saiu do mensageiro.", aviso.Corpo);
            Assert.IsTrue(historico.ObterHistorico().OfType<MensageiroIF.Dominio.MensagemSistema>().Any(m => m.Corpo == "bruno saiu do mensageiro."));
        }
        [TestMethod]
        public void Enviar_UsuarioDesconectado_RecusaMensagem()
        {
            PrepararServidor(); EnviarComando("LOGIN|ana"); EnviarComando("LOGIN|bruno"); EnviarComando("SAIR|ana");
            canal.ReceberNovas("ana"); canal.ReceberNovas("bruno");
            EnviarComando("ENVIAR|ana|bruno|2026-12-06T00:30|Ola");
            Assert.IsTrue(canal.ReceberNovas("ana").Contains("ERRO|NAO_CONECTADO"));
            Assert.AreEqual(0, canal.ReceberNovas("bruno").Count);
            Assert.AreEqual(0, historico.ObterHistorico().OfType<MensagemTexto>().Count());
        }
    }
}
