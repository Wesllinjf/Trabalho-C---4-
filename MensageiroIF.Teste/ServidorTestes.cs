using System.Collections.Generic;
using MensageiroIF.Infraestrutura;
using MensageiroIF.Servico;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using MensageiroIF.Dominio;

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

            Assert.AreEqual(
                1,
                historico.ObterHistorico()
                    .OfType<MensagemTexto>().Count());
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

            Assert.AreEqual(0,
                historico.ObterHistorico()
                    .OfType<MensagemTexto>().Count());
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

            Assert.AreEqual(0,
                historico.ObterHistorico()
                    .OfType<MensagemTexto>().Count());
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
    }
}
