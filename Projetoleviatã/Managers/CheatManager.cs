using Projetoleviata;
using Projetoleviatã.Entities;

namespace Projetoleviatã.Managers
{
    public static class CheatManager
    {
        public static void ProcessarComando(string comando, Jogador jogador)
        {
            string[] partes = comando.ToLower().Split(' ');
            string acao = partes[0];

            switch (acao)
            {
                case "godmode":
                    // Adicionaremos uma propriedade IsGodMode ao Jogador
                    jogador.IsGodMode = !jogador.IsGodMode;
                    Console.WriteLine($"Modo Deus {(jogador.IsGodMode ? "ativado" : "desativado")}.");
                    break;

                case "givexp":
                    if (partes.Length > 1 && int.TryParse(partes[1], out int xp))
                    {
                        jogador.GanharExperiencia(xp);
                        Console.WriteLine($"{xp} de XP adicionado.");
                    }
                    else
                    {
                        Console.WriteLine("Uso: givexp <quantidade>");
                    }
                    break;

                case "giveitem":
                    if (partes.Length > 1)
                    {
                        if (partes[1] == "medigel")
                        {
                            jogador.AdicionarItemAoInventario(new Pocao("Medi-Gel Básico", "Restaura 50 de vida.", 50));
                        }
                        else
                        {
                            Console.WriteLine("Item desconhecido.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Uso: giveitem <nome_do_item>");
                    }
                    break;

                default:
                    Console.WriteLine("Comando desconhecido. Comandos: godmode, givexp, giveitem");
                    break;
            }
            Console.ReadKey();
        }
    }
}