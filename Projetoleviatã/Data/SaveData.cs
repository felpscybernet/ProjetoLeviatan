using Projetoleviata;

namespace Projetoleviatã.Data
{
    public class SaveData
    {
        // CORREÇÃO: Inicializamos as propriedades para evitar erros de nulabilidade.
        public JogadorData JogadorPrincipal { get; set; } = new JogadorData();
        public List<JogadorData> Equipe { get; set; } = new List<JogadorData>();
        public string MissaoAtualTitulo { get; set; } = string.Empty;
    }

    public class JogadorData
    {
        public string Nome { get; set; } = string.Empty;
        public ClassePersonagem Classe { get; set; }
        public int Nivel { get; set; }
        public int Experiencia { get; set; }
        public int PontosDeAtributo { get; set; }
        public int Forca { get; set; }
        public int PoderBiotico { get; set; }
    }
}