using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

using PhysicsSimulator.Simulation;
using PhysicsSimulator.Rendering.Meshes;
using PhysicsSimulator.Rendering.Cameras;
using PhysicsSimulator.Rendering.Renderers;
using PhysicsSimulator.Configuration.Models;

namespace PhysicsSimulator.App.Windows
{
    public sealed class SimulationWindow : GameWindow
    {
        private readonly SimulationConfiguration _configuration;

        private SimulationController _simulation = null!;

        private Renderer _renderer = null!;

        private readonly MeshLibrary _meshLibrary = new();

        private readonly Camera _camera = new(
            new Vector3(0, 5, 20)
        );

        public SimulationWindow(
            GameWindowSettings gameSettings,
            NativeWindowSettings windowSettings,
            SimulationConfiguration configuration
        ) : base(gameSettings, windowSettings)
        {
            ArgumentNullException.ThrowIfNull(configuration);

            _configuration = configuration;
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            VSync = VSyncMode.On;

            _renderer = new Renderer();

            _renderer.Resize(
                FramebufferSize.X,
                FramebufferSize.Y
            );

            _simulation = SimulationFactory.Create(
                _configuration,
                _meshLibrary
            );

            CursorState = CursorState.Grabbed;

            Console.WriteLine(
                $"Simulation: {_configuration.Name}"
            );

            Console.WriteLine(
                $"Bodies: {_simulation.Objects.Count}"
            );

            Console.WriteLine(
                $"Time step: {_simulation.FixedTimeStep.Seconds} s"
            );
        }

        protected override void OnRenderFrame(
            FrameEventArgs args
        )
        {
            base.OnRenderFrame(args);

            if (FramebufferSize.X <= 0 ||
                FramebufferSize.Y <= 0)
                return;

            _renderer.Render(
                _simulation.Scene,
                _camera,
                FramebufferSize.X,
                FramebufferSize.Y
            );

            SwapBuffers();
        }

        protected override void OnUpdateFrame(
            FrameEventArgs args
        )
        {
            base.OnUpdateFrame(args);

            if (IsFocused)
            {
                HandleSimulationInput();
                HandleRenderingInput();

                if (HandleCursor())
                {
                    UpdateCamera((float)args.Time);
                }
            }

            _simulation.Update(args.Time);

            Title =
                $"{_configuration.Name} | " +
                $"Time: {_simulation.ElapsedTime.Seconds:F2} s | " +
                $"Bodies: {_simulation.Objects.Count} | " +
                $"{(_simulation.IsPaused ? "Paused" : "Running")}";
        }

        private void HandleSimulationInput()
        {
            if (KeyboardState.IsKeyPressed(Keys.P))
            {
                _simulation.TogglePause();
            }

            if (KeyboardState.IsKeyPressed(Keys.N) &&
                _simulation.IsPaused)
            {
                _simulation.StepOnce();
            }

            if (KeyboardState.IsKeyPressed(Keys.F5))
            {
                ResetSimulation();
            }

            if (KeyboardState.IsKeyPressed(Keys.F6))
            {
                _simulation.TimeScale *= 2;
            }

            if (KeyboardState.IsKeyPressed(Keys.F7))
            {
                _simulation.TimeScale /= 2;
            }
        }

        private void ResetSimulation()
        {
            _simulation.Clear();

            _simulation = SimulationFactory.Create(
                _configuration,
                _meshLibrary
            );

            Console.WriteLine("Simulation reset.");
        }

        private void HandleRenderingInput()
        {
            RenderSettings settings = _renderer.Settings;

            if (KeyboardState.IsKeyPressed(Keys.F1))
                settings.ShowGrid = !settings.ShowGrid;

            if (KeyboardState.IsKeyPressed(Keys.F2))
                settings.ShowAxes = !settings.ShowAxes;

            if (KeyboardState.IsKeyPressed(Keys.F3))
                settings.Wireframe = !settings.Wireframe;

            if (KeyboardState.IsKeyPressed(Keys.F11))
            {
                WindowState = WindowState == WindowState.Fullscreen
                    ? WindowState.Normal
                    : WindowState.Fullscreen;
            }
        }

        private bool HandleCursor()
        {
            if (KeyboardState.IsKeyPressed(Keys.Escape))
            {
                CursorState = CursorState.Normal;
                return false;
            }

            if (CursorState != CursorState.Grabbed)
            {
                if (MouseState.IsButtonPressed(
                    MouseButton.Left
                ))
                {
                    CursorState = CursorState.Grabbed;
                }

                return false;
            }

            return true;
        }

        private void UpdateCamera(float deltaTime)
        {
            _camera.Rotate(
                MouseState.Delta.X,
                MouseState.Delta.Y
            );

            float speed = _camera.MovementSpeed;

            if (KeyboardState.IsKeyDown(Keys.LeftShift))
                speed *= 3f;

            Vector3 movement = Vector3.Zero;

            if (KeyboardState.IsKeyDown(Keys.W))
                movement += _camera.Front;

            if (KeyboardState.IsKeyDown(Keys.S))
                movement -= _camera.Front;

            if (KeyboardState.IsKeyDown(Keys.A))
                movement -= _camera.Right;

            if (KeyboardState.IsKeyDown(Keys.D))
                movement += _camera.Right;

            if (KeyboardState.IsKeyDown(Keys.E) ||
                KeyboardState.IsKeyDown(Keys.Space))
            {
                movement += Vector3.UnitY;
            }

            if (KeyboardState.IsKeyDown(Keys.Q) ||
                KeyboardState.IsKeyDown(Keys.LeftControl))
            {
                movement -= Vector3.UnitY;
            }

            if (movement.LengthSquared > 0)
            {
                movement = Vector3.Normalize(movement);

                _camera.Position +=
                    movement * speed * deltaTime;
            }
        }

        protected override void OnFramebufferResize(
            FramebufferResizeEventArgs e
        )
        {
            base.OnFramebufferResize(e);

            _renderer?.Resize(e.Width, e.Height);
        }

        protected override void OnUnload()
        {
            _simulation?.Clear();

            _renderer?.Dispose();

            _meshLibrary.Dispose();

            base.OnUnload();
        }
    }
}
