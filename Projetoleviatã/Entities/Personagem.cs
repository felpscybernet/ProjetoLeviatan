namespace Projetoleviatã.Entities
{
    public abstract class Personagem
    {
        // ... (propriedades existentes)
        public string Nome { get; set; }
        public int Vida { get; set; }
        public int VidaMaxima { get; set; }
        public int Escudo { get; set; }
        public int EscudoMaximo { get; set; }
        public int Mana { get; set; }
        public int ManaMaxima { get; set; }
        public int Nivel { get; protected set; }
        public int Forca { get; set; }
        public int PoderBiotico { get; set; }

        // CORREÇÃO: Adicionamos as propriedades de posição que estavam faltando.
        public int PosX { get; set; }
        public int PosY { get; set; }

        public Personagem(string nome, int vida, int escudo, int mana, int forca, int poderBiotico)
        {
            // ... (atribuições existentes)
            Nome = nome;
            VidaMaxima = vida;
            Vida = VidaMaxima;
            EscudoMaximo = escudo;
            Escudo = EscudoMaximo;
            ManaMaxima = mana;
            Mana = ManaMaxima;
            Nivel = 1;
            Forca = forca;
            PoderBiotico = poderBiotico;

            // Inicializamos a posição em um lugar seguro por padrão.
            PosX = 0;
            PosY = 0;
        }

        // ... (resto da classe Personagem.cs sem alterações)
        public bool EstaVivo()
        {
            return Vida > 0;
        }
        public void ReceberDano(int dano)
        {
            Console.WriteLine($"-> {Nome} é alvo de um ataque de {dano} pontos!");
            int danoNoEscudo = Math.Min(Escudo, dano);
            Escudo -= danoNoEscudo;
            int danoRestante = dano - danoNoEscudo;
            if (danoNoEscudo > 0)
            {
                Console.WriteLine($"   O escudo absorveu {danoNoEscudo} de dano.");
            }
            if (danoRestante > 0)
            {
                Vida -= danoRestante;
                Console.WriteLine($"   {danoRestante} de dano perfurou o escudo e atingiu a vida!");
            }
            if (!EstaVivo())
            {
                Vida = 0;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"*** {Nome} foi derrotado(a)! ***");
                Console.ResetColor();
            }
        }
        public abstract void ExibirStatus();
    }
}
