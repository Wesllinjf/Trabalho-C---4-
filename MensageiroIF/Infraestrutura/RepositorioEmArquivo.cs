using System;
using System.Collections.Generic;
using System.IO;
using MensageiroIF.Contratos;
using MensageiroIF.Dominio;
using MensageiroIF.Excecoes;

namespace MensageiroIF.Infraestrutura
{
    public class RepositorioEmArquivo : IRepositorioDeMensagens
    {
        private static readonly string CAMINHO =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "historico.txt");

        private AnalisadorDeProtocolo analisador =
            new AnalisadorDeProtocolo();

        public void Guardar(Mensagem m)
        {
            string linha;

            if (m is MensagemTexto texto)
            {
                linha = analisador.MontarEnvio(texto);
            }
            else if (m is MensagemSistema sistema)
            {
                linha = analisador.MontarAviso(sistema);
            }
            else if (m is MensagemArquivo arquivoMensagem)
            {
                linha = analisador.MontarArquivo(
                    arquivoMensagem);
            }
            else
            {
                throw new ArgumentException(
                    "Tipo de mensagem invalido.");
            }

            using (Stream arquivo = File.Open(
                CAMINHO, FileMode.Append, FileAccess.Write))

            using (StreamWriter escritor =
                new StreamWriter(arquivo))
            {
                escritor.WriteLine(linha);
            }
        }

        public List<Mensagem> Listar()
        {
            List<Mensagem> mensagens =
                new List<Mensagem>();

            if (!File.Exists(CAMINHO))
            {
                return mensagens;
            }

            using (Stream arquivo = File.Open(
                CAMINHO, FileMode.Open, FileAccess.Read))

            using (StreamReader leitor =
                new StreamReader(arquivo))
            {
                string linha = leitor.ReadLine();

                while (linha != null)
                {
                    if (!string.IsNullOrWhiteSpace(linha))
                    {
                        string comando =
                            analisador.ObterComando(linha);

                        switch (comando)
                        {
                            case AnalisadorDeProtocolo.ENVIAR:

                                mensagens.Add(
                                    analisador.Analisar(linha));

                                break;

                            case AnalisadorDeProtocolo.SISTEMA:

                                mensagens.Add(
                                    analisador.AnalisarAviso(linha));

                                break;

                            case AnalisadorDeProtocolo.ARQUIVO:

                                mensagens.Add(
                                    analisador.AnalisarArquivo(linha));

                                break;

                            default:

                                throw new ProtocoloInvalidoException(
                                    "Tipo de mensagem desconhecido.");
                        }
                    }

                    linha = leitor.ReadLine();
                }
            }

            return mensagens;
        }

        public void Apagar()
        {
            if (File.Exists(CAMINHO))
            {
                File.Delete(CAMINHO);
            }
        }
    }
}
