using System;

namespace ProjetoMensagens.Canais
{
    public class Instagram : Canal
    {
        public string Perfil { get; set; }

        public Instagram(string perfil) : base("Instagram")
        {
            Perfil = perfil;
        }

        public override void EnviarMensagem(string destino, string conteudo)
        {
            Console.WriteLine($"[Instagram] Enviando de @{Perfil} para @{destino}: {conteudo}");
        }
    }
}