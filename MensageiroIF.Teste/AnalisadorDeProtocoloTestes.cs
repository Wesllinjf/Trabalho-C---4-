using System;
using MensageiroIF.Dominio;
using MensageiroIF.Infraestrutura;
using MensageiroIF.Excecoes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MensageiroIF.Teste
{
    [TestClass]
    public sealed class AnalisadorDeProtocoloTestes
    {
        [TestMethod]
        public void Analisar_LinhaValida_DevolveRemetenteCorreto()
        {
            // Preparar
            AnalisadorDeProtocolo analisador =
                new AnalisadorDeProtocolo();

            string linha =
                "ENVIAR|ana|bruno|2026-10-20T14:32|bom dia";

            // Agir
            MensagemTexto mensagem = analisador.Analisar(linha);

            // Conferir
            Assert.AreEqual("ana", mensagem.Remetente);
        }

        [TestMethod]
        public void Analisar_LinhaComCampoFaltando_LancaProtocoloInvalidoException()
        {
            AnalisadorDeProtocolo analisador =
                new AnalisadorDeProtocolo();

            try
            {
                analisador.Analisar("ENVIAR|ana|bruno");

                Assert.Fail("Era esperada uma ProtocoloInvalidoException, e nada foi lançado.");
            }
            catch (ProtocoloInvalidoException)
            {
                // Exceção esperada: o teste passa.
            }
        }


        [TestMethod]
        public void Analisar_LinhaVazia_LancaProtocoloInvalidoException()
        {
            AnalisadorDeProtocolo analisador =
                new AnalisadorDeProtocolo();

            try
            {
                analisador.Analisar("");

                Assert.Fail("Era esperada uma ProtocoloInvalidoException, e nada foi lançado.");
            }
            catch (ProtocoloInvalidoException)
            {
                // Exceção esperada: o teste passa.
            }
        }


        [TestMethod]
        public void Analisar_DestinatarioVazio_LancaProtocoloInvalidoException()
        {
            AnalisadorDeProtocolo analisador =
                new AnalisadorDeProtocolo();

            try
            {
                analisador.Analisar(
                    "ENVIAR|ana||2026-10-20T14:32|bom dia"
                );

                Assert.Fail(
                    "Era esperada uma ProtocoloInvalidoException."
                );
            }
            catch (ProtocoloInvalidoException)
            {
                // Exceção esperada.
            }
        }


        [TestMethod]
        public void Analisar_TextoComBarraVertical_PreservaConteudo()
        {
            // Preparar
            AnalisadorDeProtocolo analisador =
                new AnalisadorDeProtocolo();

            string linha =
                "ENVIAR|ana|bruno|2026-10-20T14:32|bom dia|tudo bem?";

            // Agir
            MensagemTexto mensagem = analisador.Analisar(linha);

            // Conferir
            Assert.AreEqual(
                "bom dia|tudo bem?",
                mensagem.Corpo
            );
        }


        [TestMethod]
        public void Analisar_DataInvalida_LancaProtocoloInvalidoException()
        {
            // Preparar
            AnalisadorDeProtocolo analisador =
                new AnalisadorDeProtocolo();

            string linha =
                "ENVIAR|ana|bruno|data-invalida|bom dia";

            // Agir
            try
            {
                analisador.Analisar(linha);

                // Conferir
                Assert.Fail(
                    "Era esperada uma ProtocoloInvalidoException."
                );
            }
            catch (ProtocoloInvalidoException)
            {
                // Exceção esperada: o teste passa.
            }
        }

        [TestMethod]
        public void Analisar_LinhaComEspacos_DevolveMensagemCorreta()
        {
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            MensagemTexto mensagem = analisador.Analisar("   ENVIAR|ana|bruno|2026-10-20T14:32|bom dia   ");
            Assert.AreEqual("ana", mensagem.Remetente);
            Assert.AreEqual("bruno", mensagem.Destinatario);
            Assert.AreEqual("bom dia", mensagem.Corpo);
        }
        [TestMethod]
        public void Analisar_DataInexistente_LancaProtocoloInvalidoException()
        {
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            try { analisador.Analisar("ENVIAR|ana|bruno|2026-02-30T14:32|bom dia"); Assert.Fail("Era esperada uma ProtocoloInvalidoException."); }
            catch (ProtocoloInvalidoException) { }
        }
        [TestMethod]
        public void AnalisarArquivo_ComTexto_DevolveDadosCorretos()
        {
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            MensagemArquivo mensagem = analisador.AnalisarArquivo("ARQUIVO|ana|bruno|2026-12-06T00:30|trabalho.pdf|Segue o trabalho.");
            Assert.AreEqual("ana", mensagem.Remetente);
            Assert.AreEqual("bruno", mensagem.Destinatario);
            Assert.AreEqual("trabalho.pdf", mensagem.NomeArquivo);
            Assert.AreEqual("Segue o trabalho.", mensagem.Corpo);
        }
        [TestMethod]
        public void AnalisarArquivo_SemTexto_AceitaMensagem()
        {
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            MensagemArquivo mensagem = analisador.AnalisarArquivo("ARQUIVO|ana|bruno|2026-12-06T00:30|trabalho.pdf|");
            Assert.AreEqual("trabalho.pdf", mensagem.NomeArquivo);
            Assert.AreEqual(string.Empty, mensagem.Corpo);
        }
        [TestMethod]
        public void AnalisarArquivo_SemNome_LancaProtocoloInvalidoException()
        {
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            try { analisador.AnalisarArquivo("ARQUIVO|ana|bruno|2026-12-06T00:30||Segue o trabalho."); Assert.Fail("O nome do arquivo deveria ser obrigatorio."); }
            catch (ProtocoloInvalidoException) { }
        }
        [TestMethod]
        public void AnalisarArquivo_DataInvalida_LancaProtocoloInvalidoException()
        {
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            try { analisador.AnalisarArquivo("ARQUIVO|ana|bruno|data-invalida|trabalho.pdf|"); Assert.Fail("Era esperada uma ProtocoloInvalidoException."); }
            catch (ProtocoloInvalidoException) { }
        }
        [TestMethod]
        public void AnalisarArquivo_TextoAcimaDoLimite_LancaProtocoloInvalidoException()
        {
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            string linha = "ARQUIVO|ana|bruno|2026-12-06T00:30|trabalho.pdf|" + new string('a', 251);
            try { analisador.AnalisarArquivo(linha); Assert.Fail("O limite de 250 caracteres deveria ser respeitado."); }
            catch (ProtocoloInvalidoException) { }
        }
        [TestMethod]
        public void MontarEAnalisarArquivo_PreservaDados()
        {
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            MensagemArquivo original = new MensagemArquivo
            {
                Remetente = "ana", Destinatario = "bruno", Data = new DateTime(2026, 12, 6, 0, 30, 0),
                NomeArquivo = "relatorio.pdf", Corpo = string.Empty
            };
            MensagemArquivo recuperada = analisador.AnalisarArquivo(analisador.MontarArquivo(original));
            Assert.AreEqual(original.Remetente, recuperada.Remetente);
            Assert.AreEqual(original.Destinatario, recuperada.Destinatario);
            Assert.AreEqual(original.Data, recuperada.Data);
            Assert.AreEqual(original.NomeArquivo, recuperada.NomeArquivo);
            Assert.AreEqual(original.Corpo, recuperada.Corpo);
        }
        [TestMethod]
        public void AnalisarAviso_LinhaValida_DevolveDadosCorretos()
        {
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            MensageiroIF.Dominio.MensagemSistema mensagem = analisador.AnalisarAviso("SISTEMA|servidor|2026-12-06T00:30|1|ana entrou no mensageiro.");
            Assert.AreEqual("servidor", mensagem.Remetente);
            Assert.AreEqual(1, mensagem.Prioridade);
            Assert.AreEqual("ana entrou no mensageiro.", mensagem.Corpo);
            Assert.AreEqual(new DateTime(2026, 12, 6, 0, 30, 0), mensagem.Data);
        }
        [TestMethod]
        public void AnalisarAviso_PrioridadeInvalida_LancaProtocoloInvalidoException()
        {
            AnalisadorDeProtocolo analisador = new AnalisadorDeProtocolo();
            try { analisador.AnalisarAviso("SISTEMA|servidor|2026-12-06T00:30|0|Aviso"); Assert.Fail("A prioridade deveria ser maior ou igual a 1."); }
            catch (ProtocoloInvalidoException) { }
        }
    }
}
