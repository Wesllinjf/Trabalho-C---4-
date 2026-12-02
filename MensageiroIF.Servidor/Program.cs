
using System;
using System.IO;
using System.Threading;
using MensageiroIF.Infraestrutura;
using MensageiroIF.Servico;

namespace MensageiroIF.Servidor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "MensageiroIF - Servidor";

            CanalArquivo canal =
                new CanalArquivo();

            RepositorioEmArquivo repositorio =
                new RepositorioEmArquivo();

            ServicoDeHistorico historico =
                new ServicoDeHistorico(repositorio);

            MensageiroIF.Servico.Servidor servidor =
                new MensageiroIF.Servico.Servidor(
                    canal, historico);

            Console.WriteLine("==========================");
            Console.WriteLine("    MENSAGEIRO IF");
            Console.WriteLine("    SERVIDOR INICIADO");
            Console.WriteLine("==========================");
            Console.WriteLine("Aguardando mensagens...");
            Console.WriteLine();

            while (true)
            {
                try
                {
                    servidor.ProcessarPendentes();
                }
                catch (IOException ex)
                {
                    Console.WriteLine(
                        "Erro de arquivo: " + ex.Message);
                }

                Thread.Sleep(1000);
            }
        }
    }
}
