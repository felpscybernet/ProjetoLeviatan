// Arquivo: SaveManager.cs
using Newtonsoft.Json;
using Projetoleviata;
using Projetoleviatã.Data;
using Projetoleviatã.Entities;

namespace Projetoleviatã.Managers
{
    public static class SaveManager
    {
        private static readonly string _caminhoDoArquivo = "savegame.json";

        public static void SalvarJogo(Jogador jogador, List<Jogador> equipe, Quest? missao)
        {
            // 1. Cria os objetos de dados a partir dos objetos do jogo
            JogadorData dadosJogador = new JogadorData
            {
                Nome = jogador.Nome,
                Classe = jogador.Classe, // Precisaremos adicionar isso ao Jogador
                Nivel = jogador.Nivel,
                Experiencia = jogador.Experiencia,
                PontosDeAtributo = jogador.PontosDeAtributo,
                Forca = jogador.Forca,
                PoderBiotico = jogador.PoderBiotico
            };

            List<JogadorData> dadosEquipe = new List<JogadorData>();
            foreach (var membro in equipe)
            {
                dadosEquipe.Add(new JogadorData { Nome = membro.Nome, Classe = membro.Classe });
            }

            SaveData saveData = new SaveData
            {
                JogadorPrincipal = dadosJogador,
                Equipe = dadosEquipe,
                MissaoAtualTitulo = missao?.Titulo ?? ""
            };

            // 2. Converte o objeto de save para uma string JSON
            string json = JsonConvert.SerializeObject(saveData, Formatting.Indented);

            // 3. Escreve a string no arquivo
            File.WriteAllText(_caminhoDoArquivo, json);
            Console.WriteLine("Jogo salvo com sucesso!");
        }

        public static SaveData? CarregarJogo()
        {
            if (!File.Exists(_caminhoDoArquivo))
            {
                return null; // Nenhum jogo salvo encontrado
            }

            // 1. Lê o texto do arquivo
            string json = File.ReadAllText(_caminhoDoArquivo);

            // 2. Converte a string JSON de volta para o objeto SaveData
            SaveData? saveData = JsonConvert.DeserializeObject<SaveData>(json);

            return saveData;
        }
    }
}
