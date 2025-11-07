using System;

namespace ProjetoMensagens.Canais
{
    public class WhatsApp : Canal
    {
        public string Numero { get; set; }

        public WhatsApp(string numero) : base("WhatsApp")
        {
            Numero = numero;
        }

        public override void EnviarMensagem(string destino, string conteudo)
        {
            Console.WriteLine($"[WhatsApp] Enviando para {destino}: {conteudo}");
        }
    }
}