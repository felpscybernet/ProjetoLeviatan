using Projetoleviata;
using Projetoleviatã.Managers;

namespace Projetoleviatã.Entities
{
    public class NPC : Personagem
    {
        private string _dialogoInicial;
        private string _dialogoMissaoConcluida;
        public Quest? MissaoAssociada { get; set; }

        public NPC(string nome, string dialogoInicial, string dialogoMissaoConcluida = "")
            : base(nome, 9999, 9999, 9999, 9999, 9999)
        {
            _dialogoInicial = dialogoInicial;
            _dialogoMissaoConcluida = dialogoMissaoConcluida;
        }

        public override void ExibirStatus() { }

        public void Interagir(Jogador jogador)
        {
            if (MissaoAssociada != null && MissaoAssociada.Concluida && !string.IsNullOrEmpty(_dialogoMissaoConcluida))
            {
                DialogueManager.ExibirDialogo(Nome, _dialogoMissaoConcluida);
            }
            else
            {
                DialogueManager.ExibirDialogo(Nome, _dialogoInicial);
                if (MissaoAssociada != null)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n[MISSÃO ATUALIZADA: {MissaoAssociada.Titulo}]");
                    Console.ResetColor();
                    Console.ReadKey();
                }
            }
        }
    }
}