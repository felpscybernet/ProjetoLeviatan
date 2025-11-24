using Projetoleviatã.Data;
using Projetoleviatã.Entities;
// (adicione se necessário para acessar TipoHabilidade)

namespace Projetoleviata
{
    public static class ClasseFactory
    {
        // Método para recriar um jogador a partir de dados salvos
        public static Jogador CriarJogador(JogadorData dados)
        {
            Jogador jogador = CriarJogador(dados.Classe, dados.Nome);

            // Atualiza o jogador com os dados salvos
            typeof(Personagem).GetProperty("Nivel")!.SetValue(jogador, dados.Nivel);
            jogador.Experiencia = dados.Experiencia;
            jogador.PontosDeAtributo = dados.PontosDeAtributo;
            jogador.Forca = dados.Forca;
            jogador.PoderBiotico = dados.PoderBiotico;

            return jogador;
        }

        // Método para criar um novo jogador do zero
        public static Jogador CriarJogador(ClassePersonagem classeEscolhida, string nome)
        {
            Jogador novoJogador;
            switch (classeEscolhida)
            {
                case ClassePersonagem.Soldado:
                    novoJogador = new Jogador(nome, 200, 150, 50, 15, 5);
                    novoJogador.EquiparArma(new Arma("Fuzil de Assalto M-8 Vingador", "Fuzil padrão da Aliança.", 20));
                    novoJogador.AprenderHabilidade(new Habilidade("Tiro Concussivo", "Disparo de alto impacto.", 10, 20, TipoHabilidade.Ataque));
                    novoJogador.AprenderHabilidade(new Habilidade("Adrenalina", "Aumenta o dano por um turno.", 0, 30, TipoHabilidade.Buff));
                    novoJogador.AdicionarItemAoInventario(new Pocao("Medi-Gel Básico", "Restaura 50 de vida.", 50));
                    novoJogador.AdicionarItemAoInventario(new Pocao("Medi-Gel Básico", "Restaura 50 de vida.", 50));
                    break;

                case ClassePersonagem.Biotico:
                    novoJogador = new Jogador(nome, 120, 200, 200, 5, 15);
                    novoJogador.EquiparArma(new Arma("Pistola Pesada M-3 Predador", "Arma confiável e precisa.", 10));
                    novoJogador.AprenderHabilidade(new Habilidade("Arremesso", "Lança inimigos com força telecinética.", 20, 40, TipoHabilidade.Ataque));
                    novoJogador.AprenderHabilidade(new Habilidade("Barreira", "Restaura escudos.", 0, 35, TipoHabilidade.Cura));
                    novoJogador.AdicionarItemAoInventario(new Pocao("Medi-Gel Básico", "Restaura 50 de vida.", 50));
                    break;

                case ClassePersonagem.Engenheiro:
                default:
                    novoJogador = new Jogador(nome, 150, 150, 150, 10, 10);
                    novoJogador.EquiparArma(new Arma("Submetralhadora M-4 Shuriken", "Alta cadência de tiro.", 15));
                    novoJogador.AprenderHabilidade(new Habilidade("Sobrecarga", "Causa dano massivo a escudos.", 15, 35, TipoHabilidade.Ataque));
                    novoJogador.AprenderHabilidade(new Habilidade("Drone de Combate", "Distrai inimigos.", 0, 40, TipoHabilidade.Buff));
                    novoJogador.AdicionarItemAoInventario(new Pocao("Medi-Gel Básico", "Restaura 50 de vida.", 50));
                    novoJogador.AdicionarItemAoInventario(new Pocao("Medi-Gel Básico", "Restaura 50 de vida.", 50));
                    break;
            }
            novoJogador.Classe = classeEscolhida;
            return novoJogador;
        }
    }
}