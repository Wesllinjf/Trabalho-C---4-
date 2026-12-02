
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

        public bool Entrar(
            string apelido, Action atualizarInterface)
        {
            if (Conectado)
                return false;

            UltimoErro = string.Empty;

            if (!ApelidoValido(apelido))
            {
                UltimoErro = "Apelido invalido.";
                return false;
            }

            Apelido = apelido.ToLowerInvariant();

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

        public MensagemTexto CriarMensagem(
            string destinatario, string texto)
        {
            VerificarConexao();

            if (!ApelidoValido(destinatario))
                throw new ArgumentException(
                    "Destinatario invalido.");

            if (string.IsNullOrWhiteSpace(texto))
                throw new ArgumentException(
                    "Mensagem vazia.");

            if (texto.Length > 250)
                throw new ArgumentException(
                    "Limite de 250 caracteres.");

            if (texto.Contains("\r") ||
                texto.Contains("\n"))
                throw new ArgumentException(
                    "A mensagem deve ter uma unica linha.");

            return new MensagemTexto
            {
                Remetente = Apelido,
                Destinatario =
                    destinatario.ToLowerInvariant(),
                Corpo = texto,
                Data = DateTime.Now
            };
        }

        public void EnviarMensagem(MensagemTexto mensagem)
        {
            VerificarConexao();

            canal.Enviar(
                "servidor",
                analisador.MontarEnvio(mensagem));
        }

        public void SolicitarHistorico(string contato)
        {
            VerificarConexao();

            if (!ApelidoValido(contato))
                throw new ArgumentException(
                    "Contato invalido.");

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

            canal.Enviar(
                "servidor",
                analisador.MontarSair(Apelido));

            Conectado = false;
            pendentes.Clear();
        }
    }
}
