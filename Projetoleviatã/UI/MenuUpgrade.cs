// Arquivo: MenuUpgrade.cs

// Arquivo: MenuUpgrade.cs
using Projetoleviatã.Entities;

namespace Projetoleviatã.UI
{
    public class MenuUpgrade
    {
        private Jogador _jogador;

        public MenuUpgrade(Jogador jogador)
        {
            _jogador = jogador;
        }

        public void AbrirMenuDeAtributos()
        {
            // O menu só abre se houver pontos para gastar.
            while (_jogador.PontosDeAtributo > 0)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("--- DISTRIBUA SEUS PONTOS DE ATRIBUTO ---");
                Console.ResetColor();
                Console.WriteLine($"\nPontos restantes: {_jogador.PontosDeAtributo}");
                Console.WriteLine("--------------------");
                Console.WriteLine($"[1] Força: {_jogador.Forca} (+1)");
                Console.WriteLine($"[2] Poder Biótico: {_jogador.PoderBiotico} (+1)");
                Console.WriteLine($"[3] Vida Máxima: {_jogador.VidaMaxima} (+10)");
                Console.WriteLine("--------------------");
                Console.WriteLine("[4] Sair do menu");

                ConsoleKeyInfo escolha = Console.ReadKey(true);

                switch (escolha.Key)
                {
                    case ConsoleKey.D1:
                    case ConsoleKey.NumPad1:
                        _jogador.Forca++;
                        _jogador.PontosDeAtributo--;
                        break;
                    case ConsoleKey.D2:
                    case ConsoleKey.NumPad2:
                        _jogador.PoderBiotico++;
                        _jogador.PontosDeAtributo--;
                        break;
                    case ConsoleKey.D3:
                    case ConsoleKey.NumPad3:
                        _jogador.VidaMaxima += 10;
                        _jogador.Vida += 10; // Também cura um pouco ao aumentar a vida
                        _jogador.PontosDeAtributo--;
                        break;
                    case ConsoleKey.D4:
                    case ConsoleKey.NumPad4:
                        // Sai do loop se o jogador escolher sair.
                        return;
                    default:
                        Console.WriteLine("Opção inválida. Pressione qualquer tecla para tentar novamente.");
                        Console.ReadKey();
                        break;
                }
            }
            Console.Clear();
            Console.WriteLine("Todos os pontos foram distribuídos!");
            _jogador.ExibirStatus();
            Console.WriteLine("\nPressione qualquer tecla para continuar sua jornada...");
            Console.ReadKey();
        }
    }
}
