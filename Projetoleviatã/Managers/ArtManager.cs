using System;
using System.Threading;

namespace Projetoleviata
{
    public static class ArtManager
    {
        // ---------------------------------------------------------------------
        // 🔵 FUNÇÃO DE ANIMAÇÃO: "DIGITANDO"
        // ---------------------------------------------------------------------
        public static void Digitar(string texto, int velocidade = 15)
        {
            foreach (char c in texto)
            {
                Console.Write(c);
                Thread.Sleep(velocidade);
            }
        }

        // ---------------------------------------------------------------------
        // 🔵 FADE IN (tela aparece suavemente)
        // ---------------------------------------------------------------------
        public static void FadeIn(string texto, ConsoleColor cor)
        {
            Console.Clear();
            Console.ForegroundColor = cor;

            string[] linhas = texto.Split('\n');
            foreach (string linha in linhas)
            {
                Console.WriteLine(linha);
                Thread.Sleep(40);
            }

            Console.ResetColor();
        }

        // ---------------------------------------------------------------------
        // 🔵 FADE OUT (tela some suavemente)
        // ---------------------------------------------------------------------
        public static void FadeOut(int duracao = 800)
        {
            for (int i = 0; i < 3; i++)
            {
                Console.Clear();
                Thread.Sleep(duracao / 6);
                Console.WriteLine("\n\n\n\n\nFADE...");
                Thread.Sleep(duracao / 6);
            }

            Console.Clear();
        }

        // ---------------------------------------------------------------------
        // 🔥 ASCII DO LEVIATÃ GIGANTE
        // ---------------------------------------------------------------------
        public static string LeviataAscii = @"
                         ███████████████████████████
                    ███████████████████████████████████
               ███████████████████████████████████████████
           ██████████████████████████████████████████████████
        ████████████████████████████████████████████████████████
       ████████████████████   L E V I A T Ã   ████████████████████
        ████████████████████████████████████████████████████████
           ██████████████████████████████████████████████████
               ███████████████████████████████████████████
                    ███████████████████████████████████
                         ███████████████████████████
";

        // ---------------------------------------------------------------------
        // 🔵 Mostrar ASCII gigante com fade
        // ---------------------------------------------------------------------
        public static void ExibirLeviata()
        {
            FadeIn(LeviataAscii, ConsoleColor.DarkBlue);
            Thread.Sleep(1500);
            FadeOut();
        }

        // ---------------------------------------------------------------------
        // 🔵 FUNÇÃO CENTRAL: mostrar texto centralizado em tela cheia
        // ---------------------------------------------------------------------
        public static void ExibirTelaCompleta(ConsoleColor cor, string texto)
        {
            Console.Clear();
            Console.ForegroundColor = cor;

            int largura = Console.WindowWidth;
            int altura = Console.WindowHeight;

            string[] linhas = texto.Split('\n');
            int top = (altura / 2) - (linhas.Length / 2);

            Console.SetCursorPosition(0, Math.Max(0, top));

            foreach (string linha in linhas)
            {
                int left = (largura - linha.Length) / 2;
                Console.SetCursorPosition(Math.Max(0, left), Console.CursorTop);
                Console.WriteLine(linha);
            }

            Console.ResetColor();
        }

        // ---------------------------------------------------------------------
        // 🔥 TELA DE TÍTULO
        // ---------------------------------------------------------------------
        public static void ExibirTelaTitulo()
        {
            Console.Clear();
            string titulo = @"
██╗     ███████╗██╗   ██╗██╗ █████╗ ███████╗ █████╗ ████████╗
██║     ██╔════╝██║   ██║██║██╔══██╗██╔════╝██╔══██╗╚══██╔══╝
██║     █████╗  ██║   ██║██║███████║███████╗███████║   ██║   
██║     ██╔══╝  ╚██╗ ██╔╝██║██╔══██║╚════██║██╔══██║   ██║   
███████╗███████╗ ╚████╔╝ ██║██║  ██║███████║██║  ██║   ██║   
╚══════╝╚══════╝  ╚═══╝  ╚═╝╚═╝  ╚═╝╚══════╝╚═╝  ╚═╝   ╚═╝   

                    P R O J E T O   L E V I A T Ã
";

            FadeIn(titulo, ConsoleColor.Cyan);
            Thread.Sleep(1000);

            Digitar("\n> Um RPG baseado em escolhas, destino e sacrifício...\n", 20);
            Digitar("> Pressione qualquer tecla para iniciar sua jornada.", 15);

            Console.ReadKey();
            FadeOut();
        }

        // ---------------------------------------------------------------------
        // 🔥 TELA DE VITÓRIA
        // ---------------------------------------------------------------------
        public static void ExibirTelaVitoria()
        {
            string vitoria = @"
██╗   ██╗██╗ ██████╗ ████████╗ █████╗ ████████╗ █████╗ 
╚██╗ ██╔╝██║██╔════╝ ╚══██╔══╝██╔══██╗╚══██╔══╝██╔══██╗
 ╚████╔╝ ██║██║  ███╗   ██║   ███████║   ██║   ███████║
  ╚██╔╝  ██║██║   ██║   ██║   ██╔══██║   ██║   ██╔══██║
   ██║   ██║╚██████╔╝   ██║   ██║  ██║   ██║   ██║  ██║
   ╚═╝   ╚═╝ ╚═════╝    ╚═╝   ╚═╝  ╚═╝   ╚═╝   ╚═╝  ╚═╝

            V O C Ê   D E R R O T O U   O   L E V I A T Ã !
";

            ExibirTelaCompleta(ConsoleColor.Green, vitoria);
            Thread.Sleep(1500);
        }

        // ---------------------------------------------------------------------
        // 🔥 TELA DE DERROTA
        // ---------------------------------------------------------------------
        public static void ExibirTelaDerrota()
        {
            string derrota = @"
██████╗ ███████╗██████╗  ██████╗ ████████╗ █████╗ 
██╔══██╗██╔════╝██╔══██╗██╔═══██╗╚══██╔══╝██╔══██╗
██████╔╝█████╗  ██████╔╝██║   ██║   ██║   ███████║
██╔══██╗██╔══╝  ██╔══██╗██║   ██║   ██║   ██╔══██║
██║  ██║███████╗██║  ██║╚██████╔╝   ██║   ██║  ██║
╚═╝  ██╚══════╝╚═╝  ╚═╝ ╚═════╝    ╚═╝   ╚═╝  ╚═╝

              O   L E V I A T Ã   R E N A S C E U...
";

            ExibirTelaCompleta(ConsoleColor.Red, derrota);
            Thread.Sleep(1500);
        }
    }
}
