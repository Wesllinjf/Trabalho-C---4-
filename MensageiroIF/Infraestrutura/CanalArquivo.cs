using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using MensageiroIF.Contratos;

namespace MensageiroIF.Infraestrutura
{
    public class CanalArquivo : ICanalDeComunicacao
    {
        private const string PASTA = @"C:\MensageiroIF";

        public CanalArquivo()
        {
            Directory.CreateDirectory(PASTA);
        }

        private string ObterCaminho(string apelido)
        {
            if (string.IsNullOrWhiteSpace(apelido) ||
                !Regex.IsMatch(apelido, @"^[a-zA-Z0-9_-]+$"))
            {
                throw new ArgumentException("Apelido invalido.");
            }

            return Path.Combine(
                PASTA,
                "caixa_" + apelido.ToLowerInvariant() + ".txt");
        }

        private FileStream AbrirCaixa(string caminho)
        {
            for (int tentativa = 0; ; tentativa++)
            {
                try
                {
                    return new FileStream(
                        caminho,
                        FileMode.OpenOrCreate,
                        FileAccess.ReadWrite,
                        FileShare.None);
                }
                catch (IOException)
                {
                    if (tentativa >= 5)
                        throw;

                    Thread.Sleep(50);
                }
            }
        }

        public void Enviar(string destinatario, string linha)
        {
            if (string.IsNullOrWhiteSpace(linha) ||
                linha.Contains("\r") || linha.Contains("\n"))
            {
                throw new ArgumentException("Linha invalida.");
            }

            string caminho = ObterCaminho(destinatario);

            using (FileStream arquivo = AbrirCaixa(caminho))
            {
                arquivo.Seek(0, SeekOrigin.End);

                using (StreamWriter escritor =
                    new StreamWriter(arquivo, new UTF8Encoding(false)))
                {
                    escritor.WriteLine(linha);
                }
            }
        }

        public List<string> ReceberNovas(string apelido)
        {
            List<string> linhas = new List<string>();

            string caminho = ObterCaminho(apelido);

            using (FileStream arquivo = AbrirCaixa(caminho))
            {
                using (StreamReader leitor =
                    new StreamReader(
                        arquivo, Encoding.UTF8, true, 1024, true))
                {
                    string linha;

                    while ((linha = leitor.ReadLine()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(linha))
                            linhas.Add(linha);
                    }
                }

                arquivo.SetLength(0);
            }

            return linhas;
        }
    }
}
