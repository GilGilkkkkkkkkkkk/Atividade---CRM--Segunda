using System;

namespace ProjetoMensagens.Canais
{
    public class Facebook : Canal
    {
        public string Usuario { get; set; }

        public Facebook(string usuario) : base("Facebook")
        {
            Usuario = usuario;
        }

        public override void EnviarMensagem(string destino, string conteudo)
        {
            Console.WriteLine($"[Facebook] Enviando de {Usuario} para {destino}: {conteudo}");
        }
    }
}