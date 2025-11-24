// Arquivo: Arma.cs
namespace Projetoleviata
{
    // Arma é um tipo específico de Item. Por isso, ela herda de Item.
    public class Arma : Item
    {
        public int Dano { get; private set; }

        // O construtor da Arma chama o construtor da classe base (Item)
        // para preencher o nome e a descrição, e depois preenche o dano.
        public Arma(string nome, string descricao, int dano) : base(nome, descricao)
        {
            Dano = dano;
        }
    }
}