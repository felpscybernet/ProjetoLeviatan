// Arquivo: DificuldadeManager.cs
using Projetoleviatã.Data;

namespace Projetoleviatã.Managers
{
    public static class DificuldadeManager
    {
        public static Dificuldade DificuldadeAtual { get; private set; }

        // Modificadores para os atributos dos inimigos
        public static double ModificadorVida { get; private set; }
        public static double ModificadorDano { get; private set; }

        public static void DefinirDificuldade(Dificuldade dificuldade)
        {
            DificuldadeAtual = dificuldade;
            switch (dificuldade)
            {
                case Dificuldade.Facil:
                    ModificadorVida = 0.8; // Inimigos com 80% da vida normal
                    ModificadorDano = 0.7; // Inimigos causam 70% do dano normal
                    break;
                case Dificuldade.Normal:
                    ModificadorVida = 1.0; // Atributos padrão
                    ModificadorDano = 1.0;
                    break;
                case Dificuldade.Dificil:
                    ModificadorVida = 1.5; // Inimigos com 150% da vida normal
                    ModificadorDano = 1.3; // Inimigos causam 130% do dano normal
                    break;
            }
        }
    }
}