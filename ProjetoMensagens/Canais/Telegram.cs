using System;

namespace ProjetoMensagens.Canais
{
    public class Telegram : Canal
    {
        public string Usuario { get; set; }

        public Telegram(string usuario) : base("Telegram")
        {
            Usuario = usuario;
        }

        public override void EnviarMensagem(string destino, string conteudo)
        {
            Console.WriteLine($"[Telegram] Enviando mensagem de @{Usuario} para @{destino}: {conteudo}");
        }
    }
}