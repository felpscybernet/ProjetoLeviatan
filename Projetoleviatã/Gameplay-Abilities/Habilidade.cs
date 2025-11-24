// Arquivo: Habilidade.cs
namespace Projetoleviata
{
    // Adicionamos um enum para os tipos de habilidade
    public enum TipoHabilidade
    {
        Ataque,
        Cura,
        Buff
    }

    public class Habilidade
    {
        public string Nome { get; private set; }
        public string Descricao { get; private set; }
        public int Dano { get; private set; } // Para dano ou quantidade de cura
        public int CustoDeMana { get; private set; }
        public TipoHabilidade Tipo { get; private set; } // Nova propriedade

        // Construtor atualizado para incluir o tipo da habilidade
        public Habilidade(string nome, string descricao, int dano, int custoDeMana, TipoHabilidade tipo)
        {
            Nome = nome;
            Descricao = descricao;
            Dano = dano;
            CustoDeMana = custoDeMana;
            Tipo = tipo;
        }
    }
}