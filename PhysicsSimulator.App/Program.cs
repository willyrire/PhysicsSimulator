using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

using PhysicsSimulator.App.Windows;
using PhysicsSimulator.Configuration;
using PhysicsSimulator.Configuration.Models;

if (args.Length == 0)
{
    Console.WriteLine(
        "Usage: PhysicsSimulator.App.exe <configuration.json>"
    );

    return;
}

Console.WriteLine(
    $"Debugger attached: {System.Diagnostics.Debugger.IsAttached}"
);

try
{
    string configurationPath = args[0];

    SimulationConfiguration configuration =
        SimulationLoader.Load(configurationPath);

    GameWindowSettings gameSettings = new()
    {
        UpdateFrequency = 120
    };

    NativeWindowSettings windowSettings = new()
    {
        ClientSize = new Vector2i(1280, 720),

        Title = configuration.Name,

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
    Console.Error.WriteLine(exception);

    Environment.ExitCode = 1;
}
