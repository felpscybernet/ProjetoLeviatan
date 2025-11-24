// Arquivo: Program.cs
namespace Projetoleviatã.Core
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // A única responsabilidade do Main agora é criar e iniciar o jogo.
            Game novoJogo = new Game();
            novoJogo.Iniciar();

            Console.WriteLine("\nFim de Jogo. Obrigado por jogar!");
        }
    }
}
