using System;

namespace ProjetoMensagens.Mensagens
{
    public class MensagemVideo : Mensagem
    {
        public int Duracao { get; set; }
        public string Formato { get; set; }

        public MensagemVideo(string conteudo, string formato, int duracao) : base(conteudo)
        {
            Duracao = duracao;
            Formato = formato;
        }

        public override void Exibir()
        {
            Console.WriteLine($"[Vídeo] {Conteudo}.{Formato} - {Duracao}s");
        }
    }
}