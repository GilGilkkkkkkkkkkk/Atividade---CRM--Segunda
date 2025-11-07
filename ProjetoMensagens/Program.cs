using System;
using ProjetoMensagens.Canais;
using ProjetoMensagens.Mensagens;

namespace ProjetoMensagens
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Escolha o canal para enviar a mensagem:");
            Console.WriteLine("1 - WhatsApp");
            Console.WriteLine("2 - Facebook");
            Console.WriteLine("3 - Instagram");
            Console.WriteLine("4 - Telegram");

            string? opcaoCanal = Console.ReadLine();
            Canal? canal = null;

            switch (opcaoCanal)
            {
                case "1":
                    Console.Write("Digite o número do WhatsApp: ");
                    string? numero = Console.ReadLine();
                    canal = new WhatsApp(numero ?? "(sem número)");
                    break;

                case "2":
                    Console.Write("Digite o usuário do Facebook: ");
                    string? usuarioFace = Console.ReadLine();
                    canal = new Facebook(usuarioFace ?? "(sem usuário)");
                    break;

                case "3":
                    Console.Write("Digite o perfil do Instagram: ");
                    string? perfil = Console.ReadLine();
                    canal = new Instagram(perfil ?? "(sem perfil)");
                    break;

                case "4":
                    Console.Write("Digite o usuário do Telegram: ");
                    string? usuarioTel = Console.ReadLine();
                    canal = new Telegram(usuarioTel ?? "(sem usuário)");
                    break;

                default:
                    Console.WriteLine("Canal inválido!");
                    return;
            }

            Console.Write("Digite o destinatário: ");
            string? destinoInput = Console.ReadLine();
            string destino = destinoInput ?? "(sem destinatário)";

            Console.WriteLine("Escolha o tipo de mensagem:");
            Console.WriteLine("1 - Texto");
            Console.WriteLine("2 - Foto");
            Console.WriteLine("3 - Vídeo");
            Console.WriteLine("4 - Arquivo");

            string? tipoMsg = Console.ReadLine();
            Mensagem? mensagem = null;

            switch (tipoMsg)
            {
                case "1":
                    Console.Write("Digite o texto: ");
                    string? texto = Console.ReadLine();
                    mensagem = new MensagemTexto(texto ?? "(mensagem vazia)");
                    break;

                case "2":
                    Console.Write("Nome da foto: ");
                    string? fotoNome = Console.ReadLine();
                    Console.Write("Formato (ex: jpg): ");
                    string? fotoFormato = Console.ReadLine();
                    mensagem = new MensagemFoto(fotoNome ?? "imagem", fotoFormato ?? "jpg");
                    break;

                case "3":
                    Console.Write("Nome do vídeo: ");
                    string? videoNome = Console.ReadLine();
                    Console.Write("Formato (ex: mp4): ");
                    string? videoFormato = Console.ReadLine();
                    Console.Write("Duração em segundos: ");
                    bool ok = int.TryParse(Console.ReadLine(), out int duracao);
                    mensagem = new MensagemVideo(videoNome ?? "video", videoFormato ?? "mp4", ok ? duracao : 0);
                    break;

                case "4":
                    Console.Write("Nome do arquivo: ");
                    string? arqNome = Console.ReadLine();
                    Console.Write("Formato (ex: pdf): ");
                    string? arqFormato = Console.ReadLine();
                    mensagem = new MensagemArquivo(arqNome ?? "documento", arqFormato ?? "pdf");
                    break;

                default:
                    Console.WriteLine("Tipo inválido!");
                    return;
            }

            canal.EnviarMensagem(destino, mensagem.Conteudo);
            mensagem.Exibir();
        }
    }