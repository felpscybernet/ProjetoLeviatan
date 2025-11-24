// Arquivo: DialogueManager.cs
using Projetoleviatã.UI;

namespace Projetoleviatã.Managers
{
    public static class DialogueManager
    {
        public static void ExibirDialogo(string nomePersonagem, string dialogo)
        {
            Console.Clear();
            UIHelper.DesenharCaixa(5, 5, 70, 8);
            UIHelper.EscreverNaCaixa(5, 5, nomePersonagem);

            // Lógica para quebrar o texto em linhas que caibam na caixa
            List<string> linhas = QuebrarTexto(dialogo, 66);
            for (int i = 0; i < linhas.Count; i++)
            {
                Console.SetCursorPosition(7, 7 + i);
                Console.Write(linhas[i]);
            }

            Console.SetCursorPosition(7, 12);
            Console.Write("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private static List<string> QuebrarTexto(string texto, int larguraMax)
        {
            List<string> resultado = new List<string>();
            string[] palavras = texto.Split(' ');
            string linhaAtual = "";

            foreach (var palavra in palavras)
            {
                if ((linhaAtual + palavra).Length > larguraMax)
                {
                    resultado.Add(linhaAtual.Trim());
                    linhaAtual = "";
                }
                linhaAtual += palavra + " ";
            }
            if (!string.IsNullOrWhiteSpace(linhaAtual))
            {
                resultado.Add(linhaAtual.Trim());
            }
            return resultado;
        }
    }
}