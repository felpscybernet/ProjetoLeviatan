// Arquivo: Pocao.cs
namespace Projetoleviata
{
    // Pocao é um tipo específico de Item.
    public class Pocao : Item
    {
        public int QuantidadeDeCura { get; private set; }

        public Pocao(string nome, string descricao, int quantidadeDeCura)
            : base(nome, descricao)
        {
            QuantidadeDeCura = quantidadeDeCura;
        }
    }
}