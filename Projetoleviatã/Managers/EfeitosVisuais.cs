using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

public static class EfeitosVisuais
{
    // ============
    //  DIGITAÇÃO
    // ============
    public static void Digitar(string texto, int velocidade = 20)
    {
        foreach (char c in texto)
        {
            Console.Write(c);
            Thread.Sleep(velocidade);
        }
        Console.WriteLine();
    }

    // ============
    //  FADE-IN
    // ============
    public static void FadeIn(string texto, int delay = 5)
    {
        Console.ForegroundColor = ConsoleColor.Black;

        foreach (ConsoleColor cor in Enum.GetValues(typeof(ConsoleColor)))
        {
            Console.Clear();
            Console.ForegroundColor = cor;
            Console.WriteLine(texto);
            Thread.Sleep(delay);
        }
    }

    // ============
    //  FADE-OUT
    // ============
    public static void FadeOut(string texto, int delay = 5)
    {
        foreach (ConsoleColor cor in Enum.GetValues(typeof(ConsoleColor)))
        {
            Console.Clear();
            Console.ForegroundColor = cor;
            Console.WriteLine(texto);
            Thread.Sleep(delay);
        }

        Console.Clear();
    }

    // ============
    //  SHAKE EFFECT
    // ============
    public static void Tremor(string texto, int intensidade = 3, int repeticoes = 10)
    {
        var rand = new Random();

        for (int i = 0; i < repeticoes; i++)
        {
            Console.Clear();
            Console.SetCursorPosition(
                rand.Next(-intensidade, intensidade),
                rand.Next(-intensidade, intensidade)
            );

            Console.WriteLine(texto);
            Thread.Sleep(50);
        }

        Console.Clear();
        Console.WriteLine(texto);
    }

    // ============
    //  GLITCH / RAIO
    // ============
    public static void EfeitoRaio(string texto, int flashes = 6)
    {
        for (int i = 0; i < flashes; i++)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            Console.WriteLine(texto);
            Thread.Sleep(50);

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.Clear();
            Console.WriteLine(texto);
            Thread.Sleep(30);
        }

        Console.ResetColor();
    }

    // ====================================
    //  MÚSICA DE FUNDO (SIMULADA)
    // ====================================

    private static CancellationTokenSource? _musicCts;

    public static void IniciarMusica()
    {
        PararMusica();
        _musicCts = new CancellationTokenSource();

        var token = _musicCts.Token;

        Task.Run(() =>
        {
            while (!token.IsCancellationRequested)
            {
#if WINDOWS
                Console.Beep(440, 200);
                Console.Beep(660, 200);
#endif
                Thread.Sleep(200);
            }
        }, token);
    }

    public static void PararMusica()
    {
        if (_musicCts != null)
        {
            _musicCts.Cancel();
            _musicCts.Dispose();
            _musicCts = null;
        }
    }
}
