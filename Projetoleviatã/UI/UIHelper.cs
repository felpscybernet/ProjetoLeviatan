// Arquivo: UIHelper.cs
namespace Projetoleviatã.UI
{
    public static class UIHelper
    {
        // Desenha uma caixa simples na tela
        public static void DesenharCaixa(int x, int y, int largura, int altura)
        {
            Console.SetCursorPosition(x, y);
            Console.Write("╔");
            for (int i = 0; i < largura - 2; i++) Console.Write("═");
            Console.Write("╗");

            for (int i = 1; i < altura - 1; i++)
            {
                Console.SetCursorPosition(x, y + i);
                Console.Write("║");
                Console.SetCursorPosition(x + largura - 1, y + i);
                Console.Write("║");
            }

            Console.SetCursorPosition(x, y + altura - 1);
            Console.Write("╚");
            for (int i = 0; i < largura - 2; i++) Console.Write("═");
            Console.Write("╝");
        }

        // Limpa uma área específica do console
        public static void LimparArea(int x, int y, int largura, int altura)
        {
            string linhaVazia = new string(' ', largura);
            for (int i = 0; i < altura; i++)
            {
                Console.SetCursorPosition(x, y + i);
                Console.Write(linhaVazia);
            }
        }

        // Escreve texto em uma posição específica dentro de uma caixa
        public static void EscreverNaCaixa(int x, int y, string texto)
        {
            Console.SetCursorPosition(x + 2, y + 1);
            Console.Write(texto);
        }
    }
}