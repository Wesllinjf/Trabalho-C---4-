
using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using MensageiroIF.Contratos;
using MensageiroIF.Dominio;
using MensageiroIF.Infraestrutura;
using MensageiroIF.Excecoes;

namespace MensageiroIF.Servico
{
    public class Servidor
    {
        private ICanalDeComunicacao canal;
        private ServicoDeHistorico historico;

        private AnalisadorDeProtocolo analisador =
            new AnalisadorDeProtocolo();

        private List<string> usuariosOnline =
            new List<string>();

        public Servidor(
            ICanalDeComunicacao canal,
            ServicoDeHistorico historico)
        {
            this.canal = canal;
            this.historico = historico;
        }

        public void ProcessarPendentes()
        {
            List<string> linhas =
                canal.ReceberNovas("servidor");

            foreach (string linha in linhas)
            {
                try
                {
                    Processar(linha);
                }
                catch (IOException ex)
                {
                    Console.WriteLine(
                        "Erro de comunicacao: " + ex.Message);
                }
                catch (UnauthorizedAccessException ex)
                {
                    Console.WriteLine(
                        "Erro de acesso: " + ex.Message);
                }
            }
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

        private void Processar(string linha)
        {
            if (string.IsNullOrWhiteSpace(linha))
                return;

            linha = linha.Trim();

            string[] campos = linha.Split('|');

            if (campos.Length < 2 ||
                !ApelidoValido(campos[1]))
                return;

            string apelido =
                campos[1].ToLowerInvariant();

            string comando =
                analisador.ObterComando(linha);

            Console.WriteLine(linha);

            try
            {
                if (comando != AnalisadorDeProtocolo.LOGIN &&
                    !usuariosOnline.Contains(apelido))
                {
                    canal.Enviar(
                        apelido, "ERRO|NAO_CONECTADO");

                    return;
                }

                switch (comando)
                {
                    case AnalisadorDeProtocolo.LOGIN:

                        if (campos.Length == 2)
                            Login(apelido);
                        else
                            EnviarErro(apelido);

                        break;

                    case AnalisadorDeProtocolo.LISTAR:

                        if (campos.Length == 2)
                            EnviarLista(apelido);
                        else
                            EnviarErro(apelido);

                        break;

                    case AnalisadorDeProtocolo.ENVIAR:

                        EnviarMensagem(linha);

                        break;

                    case AnalisadorDeProtocolo.ARQUIVO:

                        EnviarArquivo(linha);

                        break;

                    case AnalisadorDeProtocolo.HISTORICO:

                        if (campos.Length == 3 &&
                            ApelidoValido(campos[2]))
                        {
                            EnviarHistorico(
                                apelido,
                                campos[2].ToLowerInvariant());
                        }
                        else
                        {
                            EnviarErro(apelido);
                        }

                        break;

                    case AnalisadorDeProtocolo.SAIR:

                        if (campos.Length == 2)
                            Sair(apelido);
                        else
                            EnviarErro(apelido);

                        break;

                    default:

                        EnviarErro(apelido);

                        break;
                }
            }
            catch (ProtocoloInvalidoException)
            {
                EnviarErro(apelido);
            }
        }

        private void EnviarErro(string apelido)
        {
            canal.Enviar(
                apelido, "ERRO|PROTOCOLO_INVALIDO");
        }

        private void Login(string apelido)
        {
            if (usuariosOnline.Contains(apelido))
            {
                canal.Enviar(
                    apelido, "ERRO|APELIDO_EM_USO");

                return;
            }

            usuariosOnline.Add(apelido);

            canal.Enviar(apelido, "OK|LOGIN");

            AtualizarLista();

            EnviarAviso(
                apelido + " entrou no mensageiro.",
                apelido);
        }

        private void EnviarLista(string apelido)
        {
            string linha = "LISTA|" +
                string.Join("|", usuariosOnline);

            canal.Enviar(apelido, linha);
        }

        private void AtualizarLista()
        {
            foreach (string usuario in usuariosOnline)
            {
                EnviarLista(usuario);
            }
        }

        private void EnviarAviso(
            string texto, string apelidoIgnorado)
        {
            MensagemSistema mensagem =
                new MensagemSistema
                {
                    Remetente = "servidor",
                    Data = DateTime.Now,
                    Corpo = texto,
                    Prioridade = 1
                };

            historico.AdicionarMensagem(mensagem);

            string linha =
                analisador.MontarAviso(mensagem);

            foreach (string usuario in usuariosOnline)
            {
                if (usuario != apelidoIgnorado)
                {
                    canal.Enviar(usuario, linha);
                }
            }

            mensagem.Exibir();
        }

        private void EnviarMensagem(string linha)
        {
            MensagemTexto mensagem =
                analisador.Analisar(linha);

            if (!ApelidoValido(mensagem.Destinatario))
            {
                throw new ProtocoloInvalidoException(
                    "Destinatario invalido.");
            }

            mensagem.Remetente =
                mensagem.Remetente.ToLowerInvariant();

            mensagem.Destinatario =
                mensagem.Destinatario.ToLowerInvariant();

            if (!usuariosOnline.Contains(
                mensagem.Destinatario))
            {
                canal.Enviar(
                    mensagem.Remetente,
                    "ERRO|DESTINATARIO_OFFLINE");

                return;
            }

            if (string.IsNullOrWhiteSpace(mensagem.Corpo) ||
                mensagem.Corpo.Length > 250)
            {
                canal.Enviar(
                    mensagem.Remetente,
                    "ERRO|MENSAGEM_INVALIDA");

                return;
            }

            historico.AdicionarMensagem(mensagem);

            canal.Enviar(
                mensagem.Destinatario,
                analisador.MontarEnvio(mensagem));

            canal.Enviar(
                mensagem.Remetente, "OK|ENVIAR");
        }

        private void EnviarArquivo(string linha)
        {
            MensagemArquivo mensagem =
                analisador.AnalisarArquivo(linha);

            if (!ApelidoValido(mensagem.Destinatario))
            {
                throw new ProtocoloInvalidoException(
                    "Destinatario invalido.");
            }

            mensagem.Remetente =
                mensagem.Remetente.ToLowerInvariant();

            mensagem.Destinatario =
                mensagem.Destinatario.ToLowerInvariant();

            if (!usuariosOnline.Contains(
                mensagem.Destinatario))
            {
                canal.Enviar(
                    mensagem.Remetente,
                    "ERRO|DESTINATARIO_OFFLINE");

                return;
            }

            historico.AdicionarMensagem(mensagem);

            canal.Enviar(
                mensagem.Destinatario,
                analisador.MontarArquivo(mensagem));

            canal.Enviar(
                mensagem.Remetente, "OK|ARQUIVO");
        }

        private bool PertenceConversa(
            string remetente,
            string destinatario,
            string apelido,
            string contato)
        {
            bool enviada =
                remetente == apelido &&
                destinatario == contato;

            bool recebida =
                remetente == contato &&
                destinatario == apelido;

            return enviada || recebida;
        }

        private void EnviarHistorico(
            string apelido, string contato)
        {
            foreach (Mensagem m in
                historico.ObterHistorico())
            {
                if (m is MensagemTexto texto)
                {
                    if (PertenceConversa(
                        texto.Remetente,
                        texto.Destinatario,
                        apelido,
                        contato))
                    {
                        string linha =
                            analisador.MontarEnvio(texto);

                        canal.Enviar(
                            apelido,
                            "HISTORICO|" +
                            linha.Substring(7));
                    }
                }
                else if (m is MensagemArquivo arquivo)
                {
                    if (PertenceConversa(
                        arquivo.Remetente,
                        arquivo.Destinatario,
                        apelido,
                        contato))
                    {
                        string linha =
                            analisador.MontarArquivo(arquivo);

                        canal.Enviar(
                            apelido,
                            AnalisadorDeProtocolo.HISTORICO_ARQUIVO
                            + "|" + linha.Substring(8));
                    }
                }
            }

            canal.Enviar(apelido, "OK|HISTORICO");
        }

        private void Sair(string apelido)
        {
            usuariosOnline.Remove(apelido);

            AtualizarLista();

            EnviarAviso(
                apelido + " saiu do mensageiro.",
                apelido);
        }
    }
}
