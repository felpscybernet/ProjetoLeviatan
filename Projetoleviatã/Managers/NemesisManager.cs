// Arquivo: NemesisManager.cs
using Projetoleviatã.Entities;
using Projetoleviatã.Managers;

namespace Projetoleviata
{
    public static class NemesisManager
    {
        // Propriedade estática para guardar a instância do nosso Nêmesis.
        // Ele persiste entre as batalhas.
        public static Inimigo? NemesisAtual { get; private set; }

        private static Random _random = new Random();

        // Método chamado quando o jogador é derrotado.
        public static void CriarOuPromoverNemesis(Inimigo inimigoQueVenceu)
        {
            Console.WriteLine("Um inimigo se fortaleceu com sua derrota...");

            // Se já existe um Nêmesis, ele fica ainda mais forte.
            if (NemesisAtual != null)
            {
                NemesisAtual.VidaMaxima = (int)(NemesisAtual.VidaMaxima * 1.3);
                NemesisAtual.Forca = (int)(NemesisAtual.Forca * 1.2);
                NemesisAtual.Nome = $"O Implacável {NemesisAtual.Nome}";
                Console.WriteLine($"Seu nêmesis, {NemesisAtual.Nome}, anseia por um reencontro!");
            }
            // Se não, criamos um novo a partir do inimigo que venceu a batalha.
            else
            {
                // Criamos uma NOVA instância para não modificar o inimigo original do mapa.
                NemesisAtual = new Inimigo(
                    $"O Vingativo {inimigoQueVenceu.Nome}",
                    (int)(inimigoQueVenceu.VidaMaxima * 1.5), // 50% mais vida
                    inimigoQueVenceu.EscudoMaximo,
                    inimigoQueVenceu.ManaMaxima,
                    (int)(inimigoQueVenceu.Forca * 1.3), // 30% mais força
                    inimigoQueVenceu.PoderBiotico,
                    inimigoQueVenceu.XpConcedido * 3, // Recompensa triplicada
                    inimigoQueVenceu.ComportamentoAI
                );
                NemesisAtual.IsNemesis = true; // Marcamos ele como Nêmesis
                Console.WriteLine($"Um novo nêmesis surgiu: {NemesisAtual.Nome}!");
            }
            Console.ReadKey();
        }

        // Este método tenta substituir um inimigo normal pelo Nêmesis no início de uma batalha.
        public static void TentarInjetarNemesis(List<Inimigo> inimigosDaBatalha)
        {
            // Se não houver um Nêmesis ou a lista de inimigos estiver vazia, não faz nada.
            if (NemesisAtual == null || !inimigosDaBatalha.Any())
            {
                return;
            }

            // Chance de 30% do Nêmesis aparecer.
            if (_random.Next(1, 101) <= 30)
            {
                // Substitui o primeiro inimigo da lista pelo Nêmesis.
                // Resetamos a vida e escudo dele para o máximo para a nova batalha.
                NemesisAtual.Vida = NemesisAtual.VidaMaxima;
                NemesisAtual.Escudo = NemesisAtual.EscudoMaximo;
                inimigosDaBatalha[0] = NemesisAtual;

                // Podemos usar o DialogueManager para um anúncio dramático.
                DialogueManager.ExibirDialogo(NemesisAtual.Nome, "Nós nos encontramos novamente... mas desta vez, apenas um sairá vivo!");
            }
        }

        // Limpa o Nêmesis depois que ele for derrotado.
        public static void NemesisDerrotado()
        {
            if (NemesisAtual != null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\nVocê finalmente derrotou seu nêmesis, {NemesisAtual.Nome}!");
                Console.ResetColor();
                NemesisAtual = null; // O Nêmesis se foi... por enquanto.
            }
        }
    }
}