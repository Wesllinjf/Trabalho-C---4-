/*
 * Integrantes:
 * - Arthur Jesus
 * - Maria Clara Villar
 * - Mirella Cristina 
 * - Vinicius
 * - Weslley
 * 
 */

using System;
using System.IO;
using System.Threading;
using System.Linq;
using System.Collections.Generic;
using MensageiroIF.Dominio;
using MensageiroIF.Contratos;
using MensageiroIF.Infraestrutura;
using MensageiroIF.Servico;
using MensageiroIF.Excecoes;

namespace MensageiroIF.Servidor
{
    // Classe responsável pela inicialização e execução do servidor.
    internal class Program
    {
        // Ponto de entrada da aplicação servidor.
        static void Main(string[] args)
        {
            Console.Title = "MensageiroIF - Servidor";

            // Define a implementação do canal de comunicação.
            ICanalDeComunicacao canal =
                new CanalArquivo();

            // Define a implementação responsável pela
            // persistência das mensagens em arquivo.
            IRepositorioDeMensagens repositorio =
                new RepositorioEmArquivo();

            // Cria o serviço de histórico utilizando
            // o repositório por injeção de dependência.
            ServicoDeHistorico historico =
                new ServicoDeHistorico(repositorio);

            // Inicializa o servidor com suas dependências.
            MensageiroIF.Servico.Servidor servidor =
                new MensageiroIF.Servico.Servidor(
                    canal, historico);

            // Apresenta as informações iniciais do servidor.
            Console.WriteLine("==========================");
            Console.WriteLine("    MENSAGEIRO IF");
            Console.WriteLine("    SERVIDOR INICIADO");
            Console.WriteLine("==========================");
            Console.WriteLine("Aguardando mensagens...");
            Console.WriteLine("Pressione R para exibir o relatorio.");
            Console.WriteLine();

            // Mantém o servidor em execução contínua.
            while (true)
            {
                try
                {
                    // Processa os comandos recebidos dos clientes.
                    servidor.ProcessarPendentes();

                    // Verifica se existe uma tecla disponível
                    // sem interromper o processamento do servidor.
                    if (!Console.IsInputRedirected &&
                        Console.KeyAvailable)
                    {
                        ConsoleKeyInfo tecla =
                            Console.ReadKey(true);

                        // Exibe o relatório ao pressionar R.
                        if (tecla.Key == ConsoleKey.R)
                            ExibirRelatorio(historico);
                    }
                }
                catch (IOException ex)
                {
                    // Trata possíveis erros de manipulação de arquivos.
                    Console.WriteLine(
                        "Erro de arquivo: " + ex.Message);
                }
                catch (UnauthorizedAccessException ex)
                {
                    // Trata problemas de permissão de acesso.
                    Console.WriteLine(
                        "Erro de acesso: " + ex.Message);
                }
                catch (ProtocoloInvalidoException ex)
                {
                    // Trata erros relacionados ao protocolo.
                    Console.WriteLine(
                        "Erro de protocolo: " + ex.Message);
                }

                // Aguarda um segundo antes da próxima consulta,
                // evitando processamento contínuo sem intervalo.
                Thread.Sleep(1000);
            }
        }

        // Gera um relatório estatístico utilizando LINQ
        // sobre as mensagens armazenadas no histórico.
        private static void ExibirRelatorio(
            ServicoDeHistorico historico)
        {
            // Recupera as mensagens reais do repositório.
            List<Mensagem> mensagens =
                historico.ObterHistorico();

            // Utiliza Count com expressões lambda para
            // contabilizar cada tipo de mensagem.
            int totalTexto =
                mensagens.Count(m => m is MensagemTexto);

            int totalArquivo =
                mensagens.Count(m => m is MensagemArquivo);

            int totalSistema =
                mensagens.Count(
                    m => m is MensageiroIF.Dominio.MensagemSistema);

            // Utiliza Where para selecionar somente mensagens
            // enviadas pelos usuários, excluindo avisos do sistema.
            List<Mensagem> mensagensUsuarios =
                mensagens.Where(
                    m => m is MensagemTexto ||
                         m is MensagemArquivo).ToList();

            // Armazena os remetentes sem duplicidade.
            List<string> remetentes =
                new List<string>();

            foreach (Mensagem mensagem in mensagensUsuarios)
            {
                if (!remetentes.Contains(mensagem.Remetente))
                    remetentes.Add(mensagem.Remetente);
            }

            // Exibe os totais calculados no console.
            Console.WriteLine();
            Console.WriteLine("==============================");
            Console.WriteLine("       RELATORIO LINQ");
            Console.WriteLine("==============================");

            Console.WriteLine(
                "Mensagens de texto: " + totalTexto);

            Console.WriteLine(
                "Mensagens com arquivo: " + totalArquivo);

            Console.WriteLine(
                "Avisos do sistema: " + totalSistema);

            Console.WriteLine(
                "Total de mensagens de usuarios: " +
                mensagensUsuarios.Count);

            Console.WriteLine(
                "Total geral do historico: " +
                mensagens.Count);

            Console.WriteLine();
            Console.WriteLine("Mensagens por remetente:");

            // Contabiliza individualmente as mensagens
            // enviadas por cada usuário.
            foreach (string remetente in remetentes)
            {
                int quantidade =
                    mensagensUsuarios.Count(
                        m => m.Remetente == remetente);

                Console.WriteLine(
                    remetente + ": " + quantidade);
            }

            Console.WriteLine("==============================");
            Console.WriteLine();
        }
    }
}
