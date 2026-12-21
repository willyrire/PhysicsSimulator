using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

using PhysicsSimulator.App.Windows;
using PhysicsSimulator.Configuration;
using PhysicsSimulator.Configuration.Models;

namespace PhysicsSimulator.App;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            SimulationConfiguration? configuration = null;

            if (args.Length > 0)
            {
                configuration = SimulationLoader.Load(args[0]);
            }

            GameWindowSettings gameSettings = new()
            {
                UpdateFrequency = 120
            };

            NativeWindowSettings windowSettings = new()
            {
                ClientSize = new Vector2i(1280, 720),
                WindowState = WindowState.Maximized,
                Title = "Physics Simulator",
                API = ContextAPI.OpenGL,
                APIVersion = new Version(3, 3),
                Profile = ContextProfile.Core
            };

            using SimulationWindow window = new(
                gameSettings,
                windowSettings,
                configuration
            );

            window.Run();
        }
        catch (Exception exception)
        {
            System.Windows.Forms.MessageBox.Show(
                exception.ToString(),
                "Physics Simulator - Error"
            );

            Environment.ExitCode = 1;
        }
    }
}