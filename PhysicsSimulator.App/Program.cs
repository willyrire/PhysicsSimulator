using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using PhysicsSimulator.Rendering.Windows;

GameWindowSettings gameSettings = new()
{
    UpdateFrequency = 120
};

NativeWindowSettings windowSettings = new()
{
    ClientSize = new Vector2i(1280, 720),
    Title = "Physics Simulator",
    API = ContextAPI.OpenGL,
    APIVersion = new Version(3, 3),
    Profile = ContextProfile.Core
};

using SimulationWindow window = new(
    gameSettings,
    windowSettings
);
window.Run();
