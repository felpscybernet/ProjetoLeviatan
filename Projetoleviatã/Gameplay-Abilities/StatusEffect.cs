// Arquivo: StatusEffect.cs
namespace Projetoleviata
{
    public enum TipoDeEfeito
    {
        DanoPorTurno, // Ex: Queimando, Veneno
        Vulnerabilidade // Ex: Hackeado, Armadura Quebrada
    }

    public class StatusEffect
    {
        public string Nome { get; private set; }
        public TipoDeEfeito Tipo { get; private set; }
        public int Duracao { get; set; }
        public int Potencia { get; private set; } // Pode ser dano por turno ou % de vulnerabilidade

        public StatusEffect(string nome, TipoDeEfeito tipo, int duracao, int potencia)
        {
            Nome = nome;
            Tipo = tipo;
            Duracao = duracao;
            Potencia = potencia;
        }
    }
}