using System;

namespace ProjetoMensagens.Canais
{
    public abstract class Canal
    {
        public string Nome { get; set; }

        public Canal(string nome)
        {
            Nome = nome;
        }

        public abstract void EnviarMensagem(string destino, string conteudo);
    }
}