namespace Projetoleviatã.World
{
    public class Mapa
    {
        public string Nome { get; private set; }
        public char[,] Grid { get; private set; }
        public List<Portal> Portais { get; private set; }

        public Mapa(string nome, char[,] grid)
        {
            Nome = nome;
            Grid = grid;
            Portais = new List<Portal>();
        }
    }

    public class Portal
    {
        public int PosX { get; set; }
        public int PosY { get; set; }
        // CORREÇÃO: Inicializamos a string para garantir que ela nunca seja nula.
        public string MapaDeDestino { get; set; } = string.Empty;
        public int DestinoX { get; set; }
        public int DestinoY { get; set; }
    }
}