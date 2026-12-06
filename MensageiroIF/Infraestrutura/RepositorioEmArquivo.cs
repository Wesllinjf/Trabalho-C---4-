
using System;
using System.Collections.Generic;
using System.IO;
using MensageiroIF.Contratos;
using MensageiroIF.Dominio;
using MensageiroIF.Excecoes;

namespace MensageiroIF.Infraestrutura
{
    // Implementa o armazenamento permanente das mensagens
    // em um arquivo de texto.
    public class RepositorioEmArquivo : IRepositorioDeMensagens
    {
        // Define o caminho do arquivo de histórico
        // no diretório de execução da aplicação.
        private static readonly string CAMINHO =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "historico.txt");

        // Responsável pela conversão entre objetos
        // e linhas do protocolo.
        private AnalisadorDeProtocolo analisador =
            new AnalisadorDeProtocolo();

        // Armazena uma mensagem no arquivo de histórico.
        public void Guardar(Mensagem m)
        {
            string linha;

            // Identifica o tipo da mensagem e utiliza
            // o método correspondente para montar o protocolo.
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

            // FileMode.Append adiciona os novos registros
            // ao final do arquivo, preservando o histórico.
            using (Stream arquivo = File.Open(
                CAMINHO, FileMode.Append, FileAccess.Write))

            using (StreamWriter escritor =
                new StreamWriter(arquivo))
            {
                escritor.WriteLine(linha);
            }
        }

        // Recupera todas as mensagens armazenadas no histórico.
        public List<Mensagem> Listar()
        {
            List<Mensagem> mensagens =
                new List<Mensagem>();

            // Caso o arquivo ainda não exista,
            // retorna uma lista vazia.
            if (!File.Exists(CAMINHO))
            {
                return mensagens;
            }

            // Abre o arquivo exclusivamente para leitura.
            // Os blocos using garantem a liberação dos recursos.
            using (Stream arquivo = File.Open(
                CAMINHO, FileMode.Open, FileAccess.Read))

            using (StreamReader leitor =
                new StreamReader(arquivo))
            {
                string linha = leitor.ReadLine();

                // Percorre todas as linhas do histórico.
                while (linha != null)
                {
                    // Ignora linhas vazias.
                    if (!string.IsNullOrWhiteSpace(linha))
                    {
                        // Identifica o tipo de mensagem armazenada.
                        string comando =
                            analisador.ObterComando(linha);

                        // Reconstrói o objeto correspondente
                        // ao tipo de mensagem identificado.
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

                                // Informa que o histórico contém
                                // um tipo de mensagem desconhecido.
                                throw new ProtocoloInvalidoException(
                                    "Tipo de mensagem desconhecido.");
                        }
                    }

                    // Avança para o próximo registro.
                    linha = leitor.ReadLine();
                }
            }

            return mensagens;
        }

        // Exclui completamente o arquivo de histórico.
        public void Apagar()
        {
            if (File.Exists(CAMINHO))
            {
                File.Delete(CAMINHO);
            }
        }
    }
}
