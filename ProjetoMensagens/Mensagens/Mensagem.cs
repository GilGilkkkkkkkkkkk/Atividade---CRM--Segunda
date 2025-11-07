using System;

namespace ProjetoMensagens.Mensagens
{
    public abstract class Mensagem
    {
        public string Conteudo { get; set; }

        public Mensagem(string conteudo)
        {
            Conteudo = conteudo;
        }

        public abstract void Exibir();
    }
}