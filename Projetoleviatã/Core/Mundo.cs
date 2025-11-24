// Arquivo: Mundo.cs
using Projetoleviatã.World;

namespace Projetoleviatã.Core
{
    public class Mundo
    {
        public List<Mapa> Mapas { get; private set; }

        public Mundo()
        {
            Mapas = new List<Mapa>();
            CriarMapasDoMundo();
        }

        private void CriarMapasDoMundo()
        {
            // Mapa 1: Acampamento Inicial
            char[,] gridAcampamento = new char[,]
            {
                { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' },
                { '#', '.', '.', '.', '.', '.', '.', '.', '.', '.', '$' }, // '$' é o portal
                { '#', '.', '#', '#', '#', '.', '#', '#', '#', '.', '#' },
                { '#', '.', '.', '.', '#', '.', '#', '.', '.', '.', '#' },
                { '#', '#', '#', '.', '#', '.', '#', '.', '#', '#', '#' },
                { '#', '.', '.', '.', '.', '.', '.', '.', '.', '.', '#' },
                { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' }
            };
            Mapa acampamento = new Mapa("Acampamento Inicial", gridAcampamento);
            acampamento.Portais.Add(new Portal { PosX = 10, PosY = 1, MapaDeDestino = "Estrada Rochosa", DestinoX = 1, DestinoY = 3 });
            Mapas.Add(acampamento);

            // Mapa 2: Estrada Rochosa
            char[,] gridEstrada = new char[,]
            {
                { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' },
                { '#', '.', '.', '.', '#', '#', '#', '.', '.', '.', '#' },
                { '#', '.', '#', '.', '.', '.', '.', '.', '#', '.', '#' },
                { '$', '.', '#', '#', '#', '#', '#', '.', '#', '.', '#' }, // Portal de volta
                { '#', '.', '.', '.', '.', '.', '.', '.', '#', '.', '#' },
                { '#', '#', '#', '#', '#', '#', '#', '#', '#', '#', '#' }
            };
            Mapa estrada = new Mapa("Estrada Rochosa", gridEstrada);
            estrada.Portais.Add(new Portal { PosX = 0, PosY = 3, MapaDeDestino = "Acampamento Inicial", DestinoX = 9, DestinoY = 1 });
            Mapas.Add(estrada);
        }

        public Mapa? GetMapa(string nome)
        {
            return Mapas.FirstOrDefault(m => m.Nome == nome);
        }
    }
}