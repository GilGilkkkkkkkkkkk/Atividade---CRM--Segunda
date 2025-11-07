using System;

namespace ProjetoMensagens.Mensagens
{
    public class MensagemFoto : Mensagem
    {
        public string Formato { get; set; }

        public MensagemFoto(string conteudo, string formato) : base(conteudo)
        {
            Formato = formato;
        }

        public override void Exibir()
        {
            Console.WriteLine($"[Foto] {Conteudo}.{Formato}");
        }
    }
}