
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
    // Responsável pelo gerenciamento dos usuários e pelo
    // processamento das mensagens recebidas pelo servidor.
    public class Servidor
    {
        // Canal utilizado para comunicação com os clientes.
        private ICanalDeComunicacao canal;

        // Serviço responsável pela validação e armazenamento.
        private ServicoDeHistorico historico;

        // Responsável pela interpretação dos comandos.
        private AnalisadorDeProtocolo analisador =
            new AnalisadorDeProtocolo();

        // Lista dos usuários atualmente conectados.
        private List<string> usuariosOnline =
            new List<string>();

        // Recebe as dependências necessárias para o servidor.
        public Servidor(
            ICanalDeComunicacao canal,
            ServicoDeHistorico historico)
        {
            this.canal = canal;
            this.historico = historico;
        }

        // Recupera e processa os comandos enviados pelos clientes.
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
                    // Trata erros relacionados à comunicação por arquivos.
                    Console.WriteLine(
                        "Erro de comunicacao: " + ex.Message);
                }
                catch (UnauthorizedAccessException ex)
                {
                    // Trata problemas de permissão de acesso.
                    Console.WriteLine(
                        "Erro de acesso: " + ex.Message);
                }
            }
        }

        // Valida o formato do apelido e impede a utilização
        // do nome reservado ao servidor.
        private bool ApelidoValido(string apelido)
        {
            return !string.IsNullOrWhiteSpace(apelido)
                && Regex.IsMatch(
                    apelido, @"^[a-zA-Z0-9_-]+$")
                && !apelido.Equals(
                    "servidor",
                    StringComparison.OrdinalIgnoreCase);
        }

        // Identifica o comando recebido e direciona
        // sua execução ao método correspondente.
        private void Processar(string linha)
        {
            if (string.IsNullOrWhiteSpace(linha))
                return;

            linha = linha.Trim();

            string[] campos = linha.Split('|');

            // Verifica se existe um remetente válido.
            if (campos.Length < 2 ||
                !ApelidoValido(campos[1]))
                return;

            // Padroniza o apelido em letras minúsculas.
            string apelido =
                campos[1].ToLowerInvariant();

            string comando =
                analisador.ObterComando(linha);

            // Registra o comando no console do servidor.
            Console.WriteLine(linha);

            try
            {
                // Somente o comando LOGIN pode ser executado
                // por um usuário que ainda não está conectado.
                if (comando != AnalisadorDeProtocolo.LOGIN &&
                    !usuariosOnline.Contains(apelido))
                {
                    canal.Enviar(
                        apelido, "ERRO|NAO_CONECTADO");

                    return;
                }

                // Seleciona a operação solicitada pelo cliente.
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

                        // Rejeita comandos desconhecidos.
                        EnviarErro(apelido);

                        break;
                }
            }
            catch (ProtocoloInvalidoException)
            {
                // Informa ao cliente que o comando recebido
                // não respeita as regras do protocolo.
                EnviarErro(apelido);
            }
        }

        // Envia uma resposta de erro de protocolo ao cliente.
        private void EnviarErro(string apelido)
        {
            canal.Enviar(
                apelido, "ERRO|PROTOCOLO_INVALIDO");
        }

        // Registra um novo usuário na lista de conectados.
        private void Login(string apelido)
        {
            // Impede a utilização simultânea do mesmo apelido.
            if (usuariosOnline.Contains(apelido))
            {
                canal.Enviar(
                    apelido, "ERRO|APELIDO_EM_USO");

                return;
            }

            usuariosOnline.Add(apelido);

            // Confirma que o login foi aceito.
            canal.Enviar(apelido, "OK|LOGIN");

            // Atualiza a lista de contatos dos clientes.
            AtualizarLista();

            // Notifica os demais usuários sobre a nova conexão.
            EnviarAviso(
                apelido + " entrou no mensageiro.",
                apelido);
        }

        // Envia a lista atual de usuários conectados
        // ao cliente informado.
        private void EnviarLista(string apelido)
        {
            // Concatena os apelidos utilizando o separador
            // definido pelo protocolo.
            string linha = "LISTA|" +
                string.Join("|", usuariosOnline);

            canal.Enviar(apelido, linha);
        }

        // Distribui a lista atualizada para todos
        // os usuários conectados.
        private void AtualizarLista()
        {
            foreach (string usuario in usuariosOnline)
            {
                EnviarLista(usuario);
            }
        }

        // Cria e distribui um aviso automático do sistema.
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

            // Registra o aviso no histórico permanente.
            historico.AdicionarMensagem(mensagem);

            string linha =
                analisador.MontarAviso(mensagem);

            // Envia o aviso aos usuários conectados,
            // exceto ao usuário indicado.
            foreach (string usuario in usuariosOnline)
            {
                if (usuario != apelidoIgnorado)
                {
                    canal.Enviar(usuario, linha);
                }
            }

            // Exibe o aviso no console.
            mensagem.Exibir();
        }

        // Valida, armazena e encaminha uma mensagem de texto.
        private void EnviarMensagem(string linha)
        {
            // Converte a linha recebida em um objeto.
            MensagemTexto mensagem =
                analisador.Analisar(linha);

            if (!ApelidoValido(mensagem.Destinatario))
            {
                throw new ProtocoloInvalidoException(
                    "Destinatario invalido.");
            }

            // Padroniza os apelidos utilizados no roteamento.
            mensagem.Remetente =
                mensagem.Remetente.ToLowerInvariant();

            mensagem.Destinatario =
                mensagem.Destinatario.ToLowerInvariant();

            // Impede o envio para usuários desconectados.
            if (!usuariosOnline.Contains(
                mensagem.Destinatario))
            {
                canal.Enviar(
                    mensagem.Remetente,
                    "ERRO|DESTINATARIO_OFFLINE");

                return;
            }

            // Mensagens de texto devem possuir conteúdo
            // e respeitar o limite de 250 caracteres.
            if (string.IsNullOrWhiteSpace(mensagem.Corpo) ||
                mensagem.Corpo.Length > 250)
            {
                canal.Enviar(
                    mensagem.Remetente,
                    "ERRO|MENSAGEM_INVALIDA");

                return;
            }

            // Armazena a mensagem antes de encaminhá-la.
            historico.AdicionarMensagem(mensagem);

            // Realiza o roteamento ao destinatário correto.
            canal.Enviar(
                mensagem.Destinatario,
                analisador.MontarEnvio(mensagem));

            // Confirma o processamento ao remetente.
            canal.Enviar(
                mensagem.Remetente, "OK|ENVIAR");
        }

        // Valida, armazena e encaminha uma mensagem com anexo.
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

            // Verifica se o destinatário está conectado.
            if (!usuariosOnline.Contains(
                mensagem.Destinatario))
            {
                canal.Enviar(
                    mensagem.Remetente,
                    "ERRO|DESTINATARIO_OFFLINE");

                return;
            }

            // O serviço de histórico permite anexos sem texto,
            // desde que o nome do arquivo seja válido.
            historico.AdicionarMensagem(mensagem);

            // Encaminha os dados do anexo ao destinatário.
            // Apenas o nome do arquivo é transmitido.
            canal.Enviar(
                mensagem.Destinatario,
                analisador.MontarArquivo(mensagem));

            // Confirma o processamento da mensagem com anexo.
            canal.Enviar(
                mensagem.Remetente, "OK|ARQUIVO");
        }

        // Verifica se uma mensagem pertence à conversa
        // entre os dois usuários informados.
        private bool PertenceConversa(
            string remetente,
            string destinatario,
            string apelido,
            string contato)
        {
            // Verifica as mensagens enviadas pelo usuário.
            bool enviada =
                remetente == apelido &&
                destinatario == contato;

            // Verifica as mensagens recebidas pelo usuário.
            bool recebida =
                remetente == contato &&
                destinatario == apelido;

            return enviada || recebida;
        }

        // Recupera e envia somente as mensagens pertencentes
        // à conversa solicitada pelo cliente.
        private void EnviarHistorico(
            string apelido, string contato)
        {
            foreach (Mensagem m in
                historico.ObterHistorico())
            {
                // Verifica o tipo de mensagem armazenado.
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

                        // Substitui o comando ENVIAR
                        // pelo comando HISTORICO.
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

                        // Identifica o registro como uma
                        // mensagem com anexo do histórico.
                        canal.Enviar(
                            apelido,
                            AnalisadorDeProtocolo.HISTORICO_ARQUIVO
                            + "|" + linha.Substring(8));
                    }
                }
            }

            // Informa ao cliente que o envio do histórico terminou.
            canal.Enviar(apelido, "OK|HISTORICO");
        }

        // Remove o usuário da lista de conectados
        // e notifica os demais clientes.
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
