using Mensagemaula20.Menssagens;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;


namespace Mensagemaula20.ClassesInterface
{
    public class RepositorioEmArquivo : IRepositorioDeMensagens
    {
        private const string CAMINHO = "historico.txt";

        public void Guardar(Mensagem m)
        {
            MensagemTexto mensagem = m as MensagemTexto;

            if (mensagem == null)
            {
                throw new ArgumentException("Mensagem inváilida");
            }

            string linha = "ENVIAR|" +
            mensagem.Remetente + "|" +
            mensagem.Destinatario + "|" +
            mensagem.Data.ToString("yyyy-MM-ddTHH:mm") + "|" +
            mensagem.Corpo;

            using (Stream arquivo = File.Open(CAMINHO, FileMode.Append))
            using (StreamWriter escritor = new StreamWriter(arquivo))
            {
                escritor.WriteLine(linha);
            }
        }

        public List<Mensagem> Listar()
        {
            List<Mensagem> mensagens = new List<Mensagem>();

            if (!File.Exists(CAMINHO))
            {
                return mensagens;
            }

            using (Stream arquivo = File.Open(CAMINHO, FileMode.Open))
            using (StreamReader leitor = new StreamReader(arquivo))
            {
                string linha = leitor.ReadLine();

                while (linha != null)
                {
                    if (!string.IsNullOrWhiteSpace(linha))
                    {
                        string[] campos = linha.Split(new[] { '|' }, 5);

                        if (campos.Length != 5 || campos[0] != "ENVIAR")
                        {
                            throw new FormatException("Linha inválida no histórico: " + linha);
                        }

                        MensagemTexto mensagem = new MensagemTexto
                        {
                            Remetente = campos[1],
                            Destinatario = campos[2],
                            Data = DateTime.Parse(campos[3]),
                            Corpo = campos[4]
                        };

                        mensagens.Add(mensagem);
                    }

                    linha = leitor.ReadLine();
                }
            }

            return mensagens;
        }
    }
}

