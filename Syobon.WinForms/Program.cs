using System;
using System.Windows.Forms;
using Syobon.Audio.Sdl2;
using Syobon.Core;

namespace Syobon.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        bool enableSound = true;
        foreach (string arg in args)
        {
            if (string.Equals(arg, "-nosound", StringComparison.OrdinalIgnoreCase))
            {
                enableSound = false;
            }
        }

        string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        using var audio = new Sdl2AudioEngine();
        audio.InitializeAndLoad(baseDirectory, enableSound);

        var simulation = new SyobonSimulation(audio);
        using var assets = new AssetManager();
        assets.LoadAll(baseDirectory, simulation.State);

        using var form = new GameForm(simulation, assets, audio);
        Application.Run(form);
    }
}
