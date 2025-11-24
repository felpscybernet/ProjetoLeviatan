 using Projetoleviata;
using Projetoleviatã.Data;
using Projetoleviatã.Entities;
using Projetoleviatã.Managers;
using Projetoleviatã.World;
using System.Media;

namespace Projetoleviatã.Core
{
    public class Game
    {
        private Jogador? _jogador;
        private Mundo _mundo;
        private Mapa? _mapaAtual;
        private List<Jogador> _equipe;
        private List<Jogador> _equipeAtiva;
        private bool _jogoRodando;
        private List<NPC> _npcs;
        private Quest? _missaoAtual;

        public Game()
        {
            _mundo = new Mundo();
            _mapaAtual = _mundo.GetMapa("Acampamento Inicial");
            _jogoRodando = true;
            _npcs = new List<NPC>();
            _equipe = new List<Jogador>();
            _equipeAtiva = new List<Jogador>();
            _jogador = null;
        }

        public void Iniciar()
        {
            // Toca a música tema do jogo, se estiver no Windows
            AudioManager.TocarMusica("theme.wav");
            // Mostra o menu principal para iniciar
            MostrarMenuPrincipal();
        }

        #region // --- Lógica Principal do Jogo ---
        private void MostrarMenuPrincipal()
        {
            Console.Clear();
            // Utiliza a nova classe de arte para um título mais elaborado
            ArtManager.ExibirTelaTitulo();

            Console.WriteLine("\n[1] Novo Jogo");
            Console.WriteLine("[2] Carregar Jogo");
            Console.WriteLine("[3] Sair");

            while (true)
            {
                ConsoleKeyInfo escolha = Console.ReadKey(true);
                switch (escolha.Key)
                {
                    case ConsoleKey.D1: case ConsoleKey.NumPad1: NovoJogo(); return;
                    case ConsoleKey.D2:
                    case ConsoleKey.NumPad2:
                        if (TentarCarregarJogo()) return;
                        Console.WriteLine("Nenhum jogo salvo encontrado. Começando um novo jogo...");
                        Console.ReadKey();
                        NovoJogo();
                        return;
                    case ConsoleKey.D3: case ConsoleKey.NumPad3: _jogoRodando = false; return;
                }
            }
        }

        private void NovoJogo()
        {
            CriarPersonagem();
            PrepararMundo();
            LoopPrincipal();
        }

        private bool TentarCarregarJogo()
        {
            SaveData? saveData = SaveManager.CarregarJogo();
            if (saveData == null) return false;
            _jogador = ClasseFactory.CriarJogador(saveData.JogadorPrincipal);
            _equipe.Clear();
            foreach (var membroData in saveData.Equipe)
            {
                _equipe.Add(ClasseFactory.CriarJogador(membroData));
            }
            Console.WriteLine("Jogo carregado com sucesso!");
            Console.ReadKey();
            PrepararMundo();
            LoopPrincipal();
            return true;
        }

        private void LoopPrincipal()
        {
            if (_jogador == null) return;
            while (_jogoRodando)
            {
                DesenharMundo();
                ProcessarInput();

                if (_missaoAtual != null && _missaoAtual.Concluida)
                {
                    ExibirTelaDeVitoria();
                    _jogoRodando = false;
                }
            }
        }
        #endregion

        #region // --- Mundo e Interação ---
        private void PrepararMundo()
        {
            string dialogoInicial = "'Comandante, que bom que chegou. Nossos batedores localizaram um agente de elite dos Vazios, um 'Espectro'. Sua missão é caçá-lo e eliminá-lo.'";
            NPC oficialDeMissao = new NPC("Oficial de Missão", dialogoInicial, "'Ótimo trabalho, Comandante. Você nos deu um tempo precioso.'");
            oficialDeMissao.PosX = 5;
            oficialDeMissao.PosY = 1;

            _missaoAtual = new Quest("Caça ao Espectro", "Encontre e derrote o Espectro dos Vazios.", 500, new Pocao("Medi-Gel Forte", "Restaura 150 de vida.", 150));
            oficialDeMissao.MissaoAssociada = _missaoAtual;
            _npcs.Add(oficialDeMissao);

            string dialogoZaeed = "'Precisa de um atirador? Estou dentro se a causa for justa.'";
            NPC zaeedNPC = new NPC("Zaeed", dialogoZaeed);
            zaeedNPC.PosX = 9;
            zaeedNPC.PosY = 3;
            _npcs.Add(zaeedNPC);
        }

        private void DesenharMundo()
        {
            if (_jogador == null || _mapaAtual == null) return;
            Console.Clear();
            Console.WriteLine($"VOCÊ ESTÁ EM: {_mapaAtual.Nome}");
            Console.WriteLine("Setas: Mover | E: Interagir | I: Status | P: Pausar | $: Portal");
            Console.WriteLine("-----------------------------------------------------");

            for (int y = 0; y < _mapaAtual.Grid.GetLength(0); y++)
            {
                for (int x = 0; x < _mapaAtual.Grid.GetLength(1); x++)
                {
                    var portal = _mapaAtual.Portais.FirstOrDefault(p => p.PosX == x && p.PosY == y);
                    var npc = _npcs.FirstOrDefault(n => n.PosX == x && n.PosY == y);

                    if (x == _jogador.PosX && y == _jogador.PosY)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write('@');
                        Console.ResetColor();
                    }
                    else if (portal != null)
                    {
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.Write('$');
                        Console.ResetColor();
                    }
                    else if (npc != null)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write('!');
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write(_mapaAtual.Grid[y, x]);
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine("-----------------------------------------------------");
        }

        private void ProcessarInput()
        {
            if (_jogador == null || _mapaAtual == null) return;
            ConsoleKeyInfo input = Console.ReadKey(true);
            int proximoX = _jogador.PosX;
            int proximoY = _jogador.PosY;

            switch (input.Key)
            {
                case ConsoleKey.UpArrow: proximoY--; break;
                case ConsoleKey.DownArrow: proximoY++; break;
                case ConsoleKey.LeftArrow: proximoX--; break;
                case ConsoleKey.RightArrow: proximoX++; break;
                case ConsoleKey.E: TentarInteragir(); return;
                case ConsoleKey.I: _jogador.ExibirStatus(); Console.ReadKey(); return;
                case ConsoleKey.P: MostrarMenuDePausa(); return;
                case ConsoleKey.Escape: _jogoRodando = false; return;
                default: return;
            }

            var portal = _mapaAtual.Portais.FirstOrDefault(p => p.PosX == proximoX && p.PosY == proximoY);
            if (portal != null)
            {
                ViajarPara(portal);
                return;
            }

            if (proximoY >= 0 && proximoY < _mapaAtual.Grid.GetLength(0) && proximoX >= 0 && proximoX < _mapaAtual.Grid.GetLength(1) && _mapaAtual.Grid[proximoY, proximoX] != '#')
            {
                _jogador.PosX = proximoX;
                _jogador.PosY = proximoY;
                VerificarEncontroAleatorio();
            }
        }

        private void TentarInteragir()
        {
            if (_jogador == null) return;
            foreach (var npc in _npcs)
            {
                if (Math.Abs(npc.PosX - _jogador.PosX) <= 1 && Math.Abs(npc.PosY - _jogador.PosY) <= 1)
                {
                    npc.Interagir(_jogador);

                    if (npc.Nome == "Zaeed" && !_equipe.Any(comp => comp.Nome == "Zaeed"))
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n[ZAEED SE JUNTOU À SUA EQUIPE!]");
                        Console.ResetColor();
                        _equipe.Add(ClasseFactory.CriarJogador(ClassePersonagem.Soldado, "Zaeed"));
                        _npcs.Remove(npc);
                        Console.ReadKey();
                    }
                    return;
                }
            }
        }
        #endregion

        #region // --- Batalha e Fim de Jogo ---
        private void IniciarBatalhaComChefe()
        {
            if (_jogador == null || _missaoAtual == null) return;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Uma presença sombria se materializa... É o Espectro dos Vazios!");
            Console.ResetColor();
            Console.ReadKey();

            _equipeAtiva.Clear();
            _equipeAtiva.Add(_jogador);
            if (_equipe.Any()) _equipeAtiva.Add(_equipe.First());

            List<Inimigo> inimigos = new List<Inimigo>();
            int vidaAjustada = (int)(300 * DificuldadeManager.ModificadorVida);
            inimigos.Add(new Inimigo("Espectro dos Vazios", vidaAjustada, 150, 20, 15, 40, 200, AIType.Tatico));

            BatalhaManager batalha = new BatalhaManager(_equipeAtiva, inimigos);
            batalha.IniciarBatalha();

            if (_jogador.EstaVivo())
            {
                _missaoAtual.ConcluirQuest(_jogador);
            }
            else
            {
                _jogoRodando = false;
            }
        }

        private void ExibirTelaDeVitoria()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("MISSÃO CUMPRIDA");
            Console.ResetColor();
            Console.WriteLine("\nVocê derrotou o Espectro e frustrou os planos dos Vazios... por enquanto.");
            Console.WriteLine("O Projeto Leviatã agradece seus esforços, Comandante.");
            Console.WriteLine("\nObrigado por jogar a demo!");
        }
        #endregion

        #region // --- Métodos Auxiliares ---
        private void ViajarPara(Portal portal)
        {
            Console.WriteLine($"Viajando para {portal.MapaDeDestino}...");
            Console.ReadKey();
            _mapaAtual = _mundo.GetMapa(portal.MapaDeDestino);
            if (_mapaAtual != null && _jogador != null)
            {
                _jogador.PosX = portal.DestinoX;
                _jogador.PosY = portal.DestinoY;
            }
        }
        private void VerificarEncontroAleatorio()
        {
            if (_jogador == null) return;
            Random random = new Random();
            if (random.Next(0, 100) < 15)
            {
                if (random.Next(0, 100) < 20 && _missaoAtual != null && !_missaoAtual.Concluida)
                {
                    IniciarBatalhaComChefe();
                }
                else
                {
                    IniciarBatalhaComum();
                }
            }
        }
        private void IniciarBatalhaComum()
        {
            if (_jogador == null) return;
            Console.Clear();
            Console.WriteLine("Você encontrou inimigos!");
            Console.ReadKey();
            _equipeAtiva.Clear();
            _equipeAtiva.Add(_jogador);
            if (_equipe.Any()) _equipeAtiva.Add(_equipe.First());

            List<Inimigo> inimigos = new List<Inimigo>();
            int vidaAjustada = (int)(120 * DificuldadeManager.ModificadorVida);
            inimigos.Add(new Inimigo("Fuzileiro Vazio", vidaAjustada, 50, 10, 0, 25, 50, AIType.Tatico));
            inimigos.Add(new Inimigo("Bruto Vazio", vidaAjustada + 50, 20, 15, 0, 30, 60, AIType.Agressivo));

            // Tenta substituir um dos inimigos da lista pelo seu Nêmesis.
            NemesisManager.TentarInjetarNemesis(inimigos);

            BatalhaManager batalha = new BatalhaManager(_equipeAtiva, inimigos);
            batalha.IniciarBatalha();

            if (!_jogador.EstaVivo()) _jogoRodando = false;
        }
        private void CriarPersonagem()
        {
            Dificuldade dificuldadeEscolhida = EscolherDificuldade();
            DificuldadeManager.DefinirDificuldade(dificuldadeEscolhida);
            Console.Write("\nBem-vindo(a), Comandante. Insira seu nome: ");
            string nomeDoJogador = Console.ReadLine() ?? "Valen";
            ClassePersonagem classeEscolhida = EscolherClasse();
            _jogador = ClasseFactory.CriarJogador(classeEscolhida, nomeDoJogador);
            _jogador.PosX = 2;
            _jogador.PosY = 2;
        }
        private Dificuldade EscolherDificuldade()
        {
            Console.WriteLine("\nSelecione o nível de dificuldade:");
            Console.WriteLine("[1] Fácil");
            Console.WriteLine("[2] Normal");
            Console.WriteLine("[3] Difícil");
            while (true)
            {
                ConsoleKeyInfo escolha = Console.ReadKey(true);
                switch (escolha.Key)
                {
                    case ConsoleKey.D1: case ConsoleKey.NumPad1: return Dificuldade.Facil;
                    case ConsoleKey.D2: case ConsoleKey.NumPad2: return Dificuldade.Normal;
                    case ConsoleKey.D3: case ConsoleKey.NumPad3: return Dificuldade.Dificil;
                }
            }
        }
        private ClassePersonagem EscolherClasse()
        {
            Console.WriteLine("\nEscolha sua especialização:");
            Console.WriteLine("[1] Soldado");
            Console.WriteLine("[2] Biótico");
            Console.WriteLine("[3] Engenheiro");
            while (true)
            {
                ConsoleKeyInfo escolha = Console.ReadKey(true);
                switch (escolha.Key)
                {
                    case ConsoleKey.D1: case ConsoleKey.NumPad1: return ClassePersonagem.Soldado;
                    case ConsoleKey.D2: case ConsoleKey.NumPad2: return ClassePersonagem.Biotico;
                    case ConsoleKey.D3: case ConsoleKey.NumPad3: return ClassePersonagem.Engenheiro;
                }
            }
        }
        private void MostrarMenuDePausa()
        {
            if (_jogador == null) return;
            Console.Clear();
            Console.WriteLine("--- JOGO PAUSADO ---");
            Console.WriteLine("[1] Salvar e Sair");
            Console.WriteLine("[2] Continuar");
            while (true)
            {
                ConsoleKeyInfo escolha = Console.ReadKey(true);
                switch (escolha.Key)
                {
                    case ConsoleKey.D1:
                    case ConsoleKey.NumPad1:
                        SaveManager.SalvarJogo(_jogador, _equipe, _missaoAtual);
                        _jogoRodando = false;
                        return;
                    case ConsoleKey.D2:
                    case ConsoleKey.NumPad2:
                        return;
                }
            }
        }
        #endregion
    }
}