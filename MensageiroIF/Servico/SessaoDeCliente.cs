
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using MensageiroIF.Contratos;
using MensageiroIF.Dominio;
using MensageiroIF.Infraestrutura;

namespace MensageiroIF.Servico
{
    public class SessaoDeCliente
    {
        private ICanalDeComunicacao canal;

        private AnalisadorDeProtocolo analisador =
            new AnalisadorDeProtocolo();

        private List<string> pendentes =
            new List<string>();

        private FileStream bloqueioSessao;

        private bool entrando;

        public string Apelido { get; private set; }

        public bool Conectado { get; private set; }

        public string UltimoErro { get; private set; }

        public SessaoDeCliente(ICanalDeComunicacao canal)
        {
            this.canal = canal;
        }

        private bool ApelidoValido(string apelido)
        {
            return !string.IsNullOrWhiteSpace(apelido)
                && Regex.IsMatch(
                    apelido, @"^[a-zA-Z0-9_-]+$")
                && !apelido.Equals(
                    "servidor",
                    StringComparison.OrdinalIgnoreCase);
        }

        private bool BloquearSessao()
        {
            if (!(canal is CanalArquivo))
                return true;

            string pasta = @"C:\MensageiroIF";

            Directory.CreateDirectory(pasta);

            string caminho = Path.Combine(
                pasta,
                "sessao_" + Apelido + ".lock");

            try
            {
                bloqueioSessao = new FileStream(
                    caminho,
                    FileMode.OpenOrCreate,
                    FileAccess.ReadWrite,
                    FileShare.None);

                return true;
            }
            catch (IOException ex)
            {
                int codigo = ex.HResult & 0xFFFF;

                if (codigo == 32 || codigo == 33)
                {
                    UltimoErro = "ERRO|APELIDO_EM_USO";

                    return false;
                }

                throw;
            }
        }

        private void LiberarSessao()
        {
            if (bloqueioSessao != null)
            {
                bloqueioSessao.Dispose();

                bloqueioSessao = null;
            }
        }

        public bool Entrar(
            string apelido, Action atualizarInterface)
        {
            if (Conectado || entrando)
                return false;

            UltimoErro = string.Empty;

            if (!ApelidoValido(apelido))
            {
                UltimoErro = "Apelido invalido.";

                return false;
            }

            Apelido = apelido.ToLowerInvariant();

            entrando = true;

            try
            {
                if (!BloquearSessao())
                    return false;

                return EntrarInterno(atualizarInterface);
            }
            finally
            {
                entrando = false;

                if (!Conectado)
                {
                    LiberarSessao();

                    pendentes.Clear();
                }
            }
        }

        private bool EntrarInterno(
            Action atualizarInterface)
        {
            pendentes.Clear();

            // Limpa respostas de sessoes anteriores.
            canal.ReceberNovas(Apelido);

            // Solicita entrada ao servidor.
            canal.Enviar(
                "servidor",
                analisador.MontarLogin(Apelido));

            Stopwatch relogio = Stopwatch.StartNew();

            while (relogio.ElapsedMilliseconds < 5000)
            {
                List<string> linhas =
                    canal.ReceberNovas(Apelido);

                foreach (string linha in linhas)
                {
                    if (linha == "OK|LOGIN")
                    {
                        Conectado = true;
                    }
                    else if (!Conectado &&
                             linha.StartsWith("ERRO|"))
                    {
                        UltimoErro = linha;

                        return false;
                    }
                    else
                    {
                        pendentes.Add(linha);
                    }
                }

                if (Conectado)
                    return true;

                if (atualizarInterface != null)
                    atualizarInterface();

                Thread.Sleep(50);
            }

            UltimoErro =
                "O servidor nao respondeu.";

            return false;
        }

        private void VerificarConexao()
        {
            if (!Conectado)
            {
                throw new InvalidOperationException(
                    "Usuario nao conectado.");
            }
        }

        public void SolicitarLista()
        {
            VerificarConexao();

            canal.Enviar(
                "servidor",
                analisador.MontarListar(Apelido));
        }

        private void ValidarMensagem(
            string destinatario, string texto)
        {
            if (!ApelidoValido(destinatario))
            {
                throw new ArgumentException(
                    "Destinatario invalido.");
            }

            if (string.IsNullOrWhiteSpace(texto))
            {
                throw new ArgumentException(
                    "Mensagem vazia.");
            }

            if (texto.Length > 250)
            {
                throw new ArgumentException(
                    "Limite de 250 caracteres.");
            }

            if (texto.Contains("\r") ||
                texto.Contains("\n"))
            {
                throw new ArgumentException(
                    "A mensagem deve ter uma unica linha.");
            }
        }

        private void ValidarNomeArquivo(
            string nomeArquivo)
        {
            if (string.IsNullOrWhiteSpace(nomeArquivo))
            {
                throw new ArgumentException(
                    "Nome do arquivo invalido.");
            }

            if (nomeArquivo.IndexOfAny(
                Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new ArgumentException(
                    "Nome do arquivo invalido.");
            }
        }

        public MensagemTexto CriarMensagem(
            string destinatario, string texto)
        {
            VerificarConexao();

            ValidarMensagem(destinatario, texto);

            return new MensagemTexto
            {
                Remetente = Apelido,

                Destinatario =
                    destinatario.ToLowerInvariant(),

                Corpo = texto,

                Data = DateTime.Now
            };
        }

        public void EnviarMensagem(
            MensagemTexto mensagem)
        {
            VerificarConexao();

            if (mensagem == null ||
                mensagem.Remetente != Apelido)
            {
                throw new ArgumentException(
                    "Mensagem invalida.");
            }

            ValidarMensagem(
                mensagem.Destinatario,
                mensagem.Corpo);

            canal.Enviar(
                "servidor",
                analisador.MontarEnvio(mensagem));
        }

        public MensagemArquivo CriarMensagemArquivo(
            string destinatario,
            string texto,
            string nomeArquivo)
        {
            VerificarConexao();

            ValidarMensagem(destinatario, texto);

            ValidarNomeArquivo(nomeArquivo);

            return new MensagemArquivo
            {
                Remetente = Apelido,

                Destinatario =
                    destinatario.ToLowerInvariant(),

                Corpo = texto,

                NomeArquivo = nomeArquivo,

                Data = DateTime.Now
            };
        }

        public void EnviarArquivo(
            MensagemArquivo mensagem)
        {
            VerificarConexao();

            if (mensagem == null ||
                mensagem.Remetente != Apelido)
            {
                throw new ArgumentException(
                    "Mensagem de arquivo invalida.");
            }

            ValidarMensagem(
                mensagem.Destinatario,
                mensagem.Corpo);

            ValidarNomeArquivo(
                mensagem.NomeArquivo);

            canal.Enviar(
                "servidor",
                analisador.MontarArquivo(mensagem));
        }

        public void SolicitarHistorico(string contato)
        {
            VerificarConexao();

            if (!ApelidoValido(contato))
            {
                throw new ArgumentException(
                    "Contato invalido.");
            }

            canal.Enviar(
                "servidor",
                analisador.MontarHistorico(
                    Apelido, contato.ToLowerInvariant()));
        }

        public List<string> ReceberNovas()
        {
            VerificarConexao();

            List<string> novas =
                canal.ReceberNovas(Apelido);

            List<string> linhas =
                new List<string>(pendentes);

            linhas.AddRange(novas);

            pendentes.Clear();

            return linhas;
        }

        public void Sair()
        {
            if (!Conectado)
                return;

            try
            {
                canal.Enviar(
                    "servidor",
                    analisador.MontarSair(Apelido));
            }
            finally
            {
                Conectado = false;

                pendentes.Clear();

                LiberarSessao();
            }
        }
    }
}
