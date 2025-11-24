// Arquivo: Item.cs
namespace Projetoleviata
{
    // Esta será a classe base para TODOS os itens do jogo: armas, armaduras, poções, etc.
    public class Item
    {
        public string Nome { get; set; }
        public string Descricao { get; set; }

        public Item(string nome, string descricao)
        {
            Nome = nome;
            Descricao = descricao;
        }
    }
}