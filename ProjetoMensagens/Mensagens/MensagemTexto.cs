using System;

namespace ProjetoMensagens.Mensagens
{
    public class MensagemTexto : Mensagem
    {
        public MensagemTexto(string conteudo) : base(conteudo) { }

        public override void Exibir()
        {
            Console.WriteLine($"[Texto] {Conteudo}");
        }
    }
}