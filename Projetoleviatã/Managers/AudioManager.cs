using System.Media;

namespace Projetoleviatã.Managers
{
    public static class AudioManager
    {
        private static SoundPlayer? _musicPlayer;
        private static string _musicaAtual = "";

        public static void TocarMusica(string nomeDoFicheiro, bool loop = true)
        {
            if (!OperatingSystem.IsWindows() || _musicaAtual == nomeDoFicheiro)
            {
                return; // Não faz nada se não for Windows ou se a música já estiver a tocar
            }

            try
            {
                _musicPlayer = new SoundPlayer(nomeDoFicheiro);
                if (loop)
                {
                    _musicPlayer.PlayLooping();
                }
                else
                {
                    _musicPlayer.Play();
                }
                _musicaAtual = nomeDoFicheiro;
            }
            catch
            {
                // Ignora se o ficheiro não for encontrado
            }
        }

        public static void PararMusica()
        {
            if (OperatingSystem.IsWindows())
            {
                _musicPlayer?.Stop();
            }
            _musicaAtual = "";
        }
    }
}