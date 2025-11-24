// Arquivo: BatalhaManager.cs (Com sistema de Habilidades implementado)
using Projetoleviatã.Data;
using Projetoleviatã.Entities;
using Projetoleviatã.Managers;
using Projetoleviatã.UI;

namespace Projetoleviata
{
    public class BatalhaManager
    {
        private List<Jogador> _equipe;
        private List<Inimigo> _inimigos;
        private List<string> _logDeBatalha;

        public BatalhaManager(List<Jogador> equipe, List<Inimigo> inimigos)
        {
            _equipe = equipe;
            _inimigos = inimigos;
            _logDeBatalha = new List<string>();
        }

        public void IniciarBatalha()
        {
            Console.Clear();
            DesenharLayoutBatalha();
            AdicionarLog("Batalha iniciada!");
            Console.ReadKey();

            while (_equipe.Any(j => j.EstaVivo()) && _inimigos.Any(i => i.EstaVivo()))
            {
                foreach (var jogador in _equipe)
                {
                    if (jogador.EstaVivo() && _inimigos.Any(i => i.EstaVivo()))
                    {
                        TurnoDoJogador(jogador);
                    }
                }

                foreach (var inimigo in _inimigos)
                {
                    if (inimigo.EstaVivo() && _equipe.Any(j => j.EstaVivo()))
                    {
                        TurnoDoInimigo(inimigo);
                    }
                }
            }
            ExibirFimDeBatalha();
        }

        #region // --- Lógica da Interface (UI) ---
        private void DesenharLayoutBatalha()
        {
            Console.Clear();
            UIHelper.DesenharCaixa(0, 0, 40, 12); // Caixa da Equipe
            UIHelper.EscreverNaCaixa(0, 0, "EQUIPE");

            UIHelper.DesenharCaixa(42, 0, 40, 12); // Caixa dos Inimigos
            UIHelper.EscreverNaCaixa(42, 0, "INIMIGOS");

            UIHelper.DesenharCaixa(0, 13, 82, 10); // Caixa do Log de Batalha
            UIHelper.EscreverNaCaixa(0, 13, "LOG DE BATALHA");
        }

        private void AdicionarLog(string mensagem)
        {
            _logDeBatalha.Add(mensagem);
            if (_logDeBatalha.Count > 7)
            {
                _logDeBatalha.RemoveAt(0);
            }
            AtualizarLog();
        }

        private void AtualizarLog()
        {
            UIHelper.LimparArea(1, 15, 80, 7);
            for (int i = 0; i < _logDeBatalha.Count; i++)
            {
                Console.SetCursorPosition(2, 15 + i);
                Console.Write(_logDeBatalha[i]);
            }
        }

        private void AtualizarStatusUI()
        {
            UIHelper.LimparArea(1, 2, 38, 9);
            for (int i = 0; i < _equipe.Count; i++)
            {
                Console.SetCursorPosition(2, 2 + (i * 2));
                var j = _equipe[i];
                Console.Write($"{j.Nome} | HP: {j.Vida}/{j.VidaMaxima} | MP: {j.Mana}/{j.ManaMaxima}"); // Mostrando Mana
            }

            UIHelper.LimparArea(43, 2, 38, 9);
            for (int i = 0; i < _inimigos.Count; i++)
            {
                Console.SetCursorPosition(44, 2 + (i * 2));
                var e = _inimigos[i];
                if (e.EstaVivo())
                    Console.Write($"{e.Nome} | HP: {e.Vida}/{e.VidaMaxima} | SH: {e.Escudo}/{e.EscudoMaximo}");
                else
                    Console.Write($"{e.Nome} | --- DERROTADO ---");
            }
        }
        #endregion

        #region // --- Lógica dos Turnos ---
        private void TurnoDoJogador(Jogador jogador)
        {
            AtualizarStatusUI();
            AdicionarLog($"Turno de {jogador.Nome}. Escolha uma ação.");

            UIHelper.LimparArea(1, 24, 80, 5); // Limpa área para as opções
            Console.SetCursorPosition(2, 24);
            Console.Write("[1] Atacar [2] Habilidade [3] Item");

            ConsoleKeyInfo escolha = Console.ReadKey(true);

            switch (escolha.Key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    TurnoAtaque(jogador);
                    break;
                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    TurnoHabilidade(jogador);
                    break;
                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    TurnoItem(jogador);
                    break;
                default:
                    AdicionarLog("Opção inválida! Turno perdido.");
                    Console.ReadKey();
                    break;
            }
        }

        private void TurnoDoInimigo(Inimigo inimigo)
        {
            AdicionarLog($"Turno de {inimigo.Nome}.");

            List<Jogador> alvosVivos = _equipe.Where(j => j.EstaVivo()).ToList();
            if (!alvosVivos.Any()) return;

            Jogador? alvo = inimigo.ComportamentoAI switch
            {
                AIType.Agressivo => alvosVivos.OrderBy(j => (double)j.Vida / j.VidaMaxima).First(),
                AIType.Tatico => alvosVivos.FirstOrDefault(j => j == _equipe.First()) ?? alvosVivos[new Random().Next(alvosVivos.Count)],
                _ => alvosVivos[new Random().Next(alvosVivos.Count)],
            };

            int danoDoInimigo = (int)(inimigo.DanoBase * DificuldadeManager.ModificadorDano);
            AdicionarLog($"{inimigo.Nome} ataca {alvo.Nome}!");
            alvo.ReceberDano(danoDoInimigo);
            Console.ReadKey();
        }
        #endregion

        #region // --- Lógica das Ações ---
        private void TurnoAtaque(Jogador jogador)
        {
            Inimigo? alvo = EscolherAlvoInimigo();
            if (alvo != null)
            {
                int dano = jogador.DanoDeAtaque;
                AdicionarLog($"{jogador.Nome} ataca {alvo.Nome} com {jogador.ArmaEquipada?.Nome ?? "os punhos"}!");
                alvo.ReceberDano(dano);
                Console.ReadKey();
            }
        }

        private void TurnoHabilidade(Jogador jogador)
        {
            if (!jogador.Habilidades.Any())
            {
                AdicionarLog($"{jogador.Nome} não conhece nenhuma habilidade.");
                Console.ReadKey();
                return;
            }

            UIHelper.LimparArea(1, 24, 80, 5);
            Console.SetCursorPosition(2, 24);
            Console.Write("Escolha uma habilidade: ");
            for (int i = 0; i < jogador.Habilidades.Count; i++)
            {
                var h = jogador.Habilidades[i];
                Console.SetCursorPosition(2, 25 + i);
                Console.Write($"[{i + 1}] {h.Nome} (Custo: {h.CustoDeMana} Mana)");
            }
            Console.SetCursorPosition(2, 25 + jogador.Habilidades.Count);
            Console.Write($"[{jogador.Habilidades.Count + 1}] Voltar");

            Habilidade? habilidadeEscolhida = null;
            while (habilidadeEscolhida == null)
            {
                ConsoleKeyInfo escolha = Console.ReadKey(true);
                if (int.TryParse(escolha.KeyChar.ToString(), out int indice))
                {
                    if (indice > 0 && indice <= jogador.Habilidades.Count)
                    {
                        habilidadeEscolhida = jogador.Habilidades[indice - 1];
                    }
                    else if (indice == jogador.Habilidades.Count + 1)
                    {
                        // Não precisa redesenhar, apenas chama o turno de novo que ele já limpa a área
                        TurnoDoJogador(jogador);
                        return;
                    }
                }
            }

            if (jogador.Mana < habilidadeEscolhida.CustoDeMana)
            {
                AdicionarLog($"{jogador.Nome} não tem mana suficiente para usar {habilidadeEscolhida.Nome}!");
                Console.ReadKey();
                return;
            }

            jogador.Mana -= habilidadeEscolhida.CustoDeMana;

            switch (habilidadeEscolhida.Tipo)
            {
                case TipoHabilidade.Ataque:
                    Inimigo? alvo = EscolherAlvoInimigo();
                    if (alvo != null)
                    {
                        int danoTotal = habilidadeEscolhida.Dano + jogador.PoderBiotico;
                        AdicionarLog($"{jogador.Nome} usa {habilidadeEscolhida.Nome} em {alvo.Nome}!");
                        alvo.ReceberDano(danoTotal);
                    }
                    break;

                case TipoHabilidade.Cura:
                    jogador.Vida += habilidadeEscolhida.Dano;
                    if (jogador.Vida > jogador.VidaMaxima)
                    {
                        jogador.Vida = jogador.VidaMaxima;
                    }
                    AdicionarLog($"{jogador.Nome} usa {habilidadeEscolhida.Nome} e recupera {habilidadeEscolhida.Dano} de vida!");
                    break;

                case TipoHabilidade.Buff:
                    AdicionarLog("Sistema de Buffs em desenvolvimento!");
                    break;
            }

            Console.ReadKey();
        }

        private void TurnoItem(Jogador jogador)
        {
            AdicionarLog("Sistema de Itens em desenvolvimento!");
            Console.ReadKey();
        }

        private Inimigo? EscolherAlvoInimigo()
        {
            List<Inimigo> alvosVivos = _inimigos.Where(i => i.EstaVivo()).ToList();
            if (!alvosVivos.Any()) return null;

            UIHelper.LimparArea(1, 24, 80, 5);
            Console.SetCursorPosition(2, 24);
            string prompt = "Escolha um alvo: ";
            for (int i = 0; i < alvosVivos.Count; i++)
            {
                prompt += $"[{i + 1}] {alvosVivos[i].Nome} ";
            }
            Console.Write(prompt);

            while (true)
            {
                ConsoleKeyInfo escolha = Console.ReadKey(true);
                if (int.TryParse(escolha.KeyChar.ToString(), out int indice) && indice > 0 && indice <= alvosVivos.Count)
                {
                    return alvosVivos[indice - 1];
                }
            }
        }
        #endregion

        private void ExibirFimDeBatalha()
        {
            Console.Clear();
            if (_equipe.Any(j => j.EstaVivo()))
            {
                ArtManager.ExibirTelaVitoria(); // Arte de vitória
                Console.WriteLine("\n--- FIM DA BATALHA ---");
                int xpTotal = _inimigos.Sum(i => i.XpConcedido);
                Console.WriteLine($"A equipe ganhou {xpTotal} de XP.");
                foreach (var jogador in _equipe)
                {
                    if (jogador.EstaVivo())
                    {
                        int pontosAntes = jogador.PontosDeAtributo;
                        jogador.GanharExperiencia(xpTotal);
                        if (jogador.PontosDeAtributo > pontosAntes)
                        {
                            Console.WriteLine($"\n{jogador.Nome} subiu de nível!");
                            Console.WriteLine("Pressione qualquer tecla para abrir o menu de atributos...");
                            Console.ReadKey();
                            MenuUpgrade menu = new MenuUpgrade(jogador);
                            menu.AbrirMenuDeAtributos();
                        }
                    }
                }
            }
            else
            {
                ArtManager.ExibirTelaDerrota(); // Arte de derrota
                Console.WriteLine("\nSua equipe foi eliminada.");
            }
            Console.WriteLine("\nPressione qualquer tecla para voltar ao mapa...");
            Console.ReadKey();
        }
    }
  }