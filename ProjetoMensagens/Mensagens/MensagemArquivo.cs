using System;

namespace ProjetoMensagens.Mensagens
{
    public class MensagemArquivo : Mensagem
    {
        public string Formato { get; set; }

        public MensagemArquivo(string conteudo, string formato) : base(conteudo)
        {
            Formato = formato;
        }

        public override void Exibir()
        {
            Console.WriteLine($"[Arquivo] {Conteudo}.{Formato}");
        }
    }
}