
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using MensageiroIF.Contratos;

namespace MensageiroIF.Infraestrutura
{
    // Implementa a comunicação por arquivos de texto,
    // seguindo o contrato ICanalDeComunicacao.
    public class CanalArquivo : ICanalDeComunicacao
    {
        // Diretório compartilhado entre o cliente e o servidor.
        private const string PASTA = @"C:\MensageiroIF";

        // Garante que o diretório de comunicação exista.
        public CanalArquivo()
        {
            Directory.CreateDirectory(PASTA);
        }

        // Valida o apelido e determina o caminho
        // da caixa de mensagens do usuário.
        private string ObterCaminho(string apelido)
        {
            // Utiliza uma expressão regular para aceitar
            // somente letras, números, hífen e sublinhado.
            if (string.IsNullOrWhiteSpace(apelido) ||
                !Regex.IsMatch(apelido, @"^[a-zA-Z0-9_-]+$"))
            {
                throw new ArgumentException("Apelido invalido.");
            }

            // Padroniza o apelido em letras minúsculas.
            return Path.Combine(
                PASTA,
                "caixa_" + apelido.ToLowerInvariant() + ".txt");
        }

        // Abre a caixa de mensagens com acesso exclusivo.
        // Realiza novas tentativas caso ocorra um erro de leitura ou escrita.
        private FileStream AbrirCaixa(string caminho)
        {
            for (int tentativa = 0; ; tentativa++)
            {
                try
                {
                    // FileShare.None impede o acesso simultâneo
                    // ao arquivo enquanto ele estiver aberto.
                    return new FileStream(
                        caminho,
                        FileMode.OpenOrCreate,
                        FileAccess.ReadWrite,
                        FileShare.None);
                }
                catch (IOException)
                {
                    // Após seis tentativas, propaga a exceção.
                    if (tentativa >= 5)
                        throw;

                    // Aguarda antes de tentar novamente.
                    Thread.Sleep(50);
                }
            }
        }

        // Envia uma linha do protocolo para a caixa do destinatário.
        public void Enviar(string destinatario, string linha)
        {
            // Impede o envio de linhas vazias ou com quebras de linha.
            if (string.IsNullOrWhiteSpace(linha) ||
                linha.Contains("\r") || linha.Contains("\n"))
            {
                throw new ArgumentException("Linha invalida.");
            }

            string caminho = ObterCaminho(destinatario);

            // O using garante a liberação do arquivo após sua utilização.
            using (FileStream arquivo = AbrirCaixa(caminho))
            {
                // Posiciona a escrita no final do arquivo,
                // preservando as mensagens ainda não lidas.
                arquivo.Seek(0, SeekOrigin.End);

                // Escreve a mensagem utilizando a codificação UTF-8.
                using (StreamWriter escritor =
                    new StreamWriter(arquivo, new UTF8Encoding(false)))
                {
                    escritor.WriteLine(linha);
                }
            }
        }

        // Recupera as mensagens disponíveis na caixa do usuário.
        public List<string> ReceberNovas(string apelido)
        {
            List<string> linhas = new List<string>();

            string caminho = ObterCaminho(apelido);

            using (FileStream arquivo = AbrirCaixa(caminho))
            {
                // Realiza a leitura mantendo o FileStream aberto
                // para permitir a limpeza posterior do arquivo.
                using (StreamReader leitor =
                    new StreamReader(
                        arquivo, Encoding.UTF8, true, 1024, true))
                {
                    string linha;

                    // Percorre todas as mensagens disponíveis.
                    while ((linha = leitor.ReadLine()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(linha))
                            linhas.Add(linha);
                    }
                }

                // Esvazia a caixa após a leitura,
                // evitando que as mesmas mensagens sejam lidas novamente.
                arquivo.SetLength(0);
            }

            return linhas;
        }
    }
}
