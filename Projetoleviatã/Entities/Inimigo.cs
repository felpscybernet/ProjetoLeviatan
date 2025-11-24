using Projetoleviatã.Data;

namespace Projetoleviatã.Entities
{
    public class Inimigo : Personagem
    {
        public int XpConcedido { get; private set; }
        public int DanoBase { get; private set; }
        public AIType ComportamentoAI { get; private set; }

        public bool IsNemesis { get; set; } = false;

        // Este é o construtor correto que o Game.cs precisa chamar
        public Inimigo(string nome, int vida, int escudo, int forca, int poderBiotico, int danoBase, int xpConcedido, AIType aiType)
            : base(nome, vida, escudo, 0, forca, poderBiotico)
        {
            XpConcedido = xpConcedido;
            DanoBase = danoBase;
            ComportamentoAI = aiType;
        }

        public override void ExibirStatus()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"--- {Nome} ---");
            Console.ResetColor();
            Console.WriteLine($"Vida: {Vida} / {VidaMaxima}");
            Console.WriteLine($"Escudo: {Escudo} / {EscudoMaximo}");
            Console.WriteLine("--------------------");
        }
    }
}