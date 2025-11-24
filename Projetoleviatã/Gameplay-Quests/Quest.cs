using Projetoleviatã.Entities;

namespace Projetoleviata
{
    public class Quest
    {
        public string Titulo { get; private set; }
        public string Descricao { get; private set; }
        public bool Concluida { get; private set; } // 'private set' é o correto. A mudança vem pelo método abaixo.
        public int RecompensaXP { get; private set; }
        public Item? RecompensaItem { get; private set; }

        public Quest(string titulo, string descricao, int recompensaXP, Item? recompensaItem = null)
        {
            Titulo = titulo;
            Descricao = descricao;
            RecompensaXP = recompensaXP;
            RecompensaItem = recompensaItem;
            Concluida = false;
        }

        public void ConcluirQuest(Jogador jogador)
        {
            if (Concluida) return;

            Concluida = true; // Agora esta linha funciona, pois está dentro da própria classe.
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n[MISSÃO CONCLUÍDA: {Titulo}]");
            Console.ResetColor();

            jogador.GanharExperiencia(RecompensaXP);
            if (RecompensaItem != null)
            {
                jogador.AdicionarItemAoInventario(RecompensaItem);
            }
        }
    }
}