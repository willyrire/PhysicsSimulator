using ImGuiNET;
using PhysicsSimulator.Rendering.UI;

using Forms = System.Windows.Forms;
using PhysicsSimulator.Configuration;

using OpenTK.Graphics.OpenGL4;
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
        private bool _isMenuOpen;
        private bool _wasSimulationPaused;
        private ImGuiController _imguiController = null!;

        private SimulationController? _simulation;
        private SimulationConfiguration? _configuration;
        private bool HasSimulation => _simulation is not null;
        private readonly PauseMenu _pauseMenu = new();

        private Renderer _renderer = null!;
        private readonly MeshLibrary _meshLibrary = new();
        private readonly Camera _camera = new(
            new Vector3(0, 5, 20)
        );

        public SimulationWindow(
            GameWindowSettings gameSettings,
            NativeWindowSettings windowSettings,
            SimulationConfiguration? configuration = null
        ) : base(gameSettings, windowSettings)
        {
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

            _imguiController = new ImGuiController(
                ClientSize.X,
                ClientSize.Y
            );

            _pauseMenu.ResumeRequested += ToggleMenu;

            _pauseMenu.RestartRequested += ResetSimulation;

            _pauseMenu.ExitRequested += Close;

            _pauseMenu.OpenSimulationRequested += OpenSimulationDialog;

            if (_configuration is not null)
            {
                _simulation = SimulationFactory.Create(
                    _configuration,
                    _meshLibrary
                );

                CursorState = CursorState.Grabbed;
                _isMenuOpen = false;
            }
            else
            {
                CursorState = CursorState.Normal;
                _isMenuOpen = true;
            }
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            if (FramebufferSize.X <= 0 ||
                FramebufferSize.Y <= 0)
                return;

            if (_simulation is not null)
            {
                _renderer.Render(
                    _simulation.Scene,
                    _camera,
                    FramebufferSize.X,
                    FramebufferSize.Y
                );
            }
            else
            {
                GL.ClearColor(0.05f, 0.07f, 0.10f, 1.0f);

                GL.Clear(
                    ClearBufferMask.ColorBufferBit |
                    ClearBufferMask.DepthBufferBit
                );
            }

            _imguiController.Update(this, (float)args.Time);

            if (_isMenuOpen || _simulation is null)
            {
                _pauseMenu.Draw(HasSimulation);
            }

            _imguiController.Render();

            SwapBuffers();
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            if (_simulation is null || _configuration is null)
            {
                Title = "Physics Simulator";
                return;
            }

            if (IsFocused)
            {
                if (KeyboardState.IsKeyPressed(Keys.Escape))
                {
                    ToggleMenu();
                }

                if (!_isMenuOpen)
                {
                    HandleSimulationInput();
                    HandleRenderingInput();

                    UpdateCamera((float)args.Time);
                }
            }

            if (!_isMenuOpen)
            {
                _simulation.Update(args.Time);
            }

            Title =
                $"{_configuration.Name} | " +
                $"Time: {_simulation.ElapsedTime.Seconds:F2} s | " +
                $"Bodies: {_simulation.Objects.Count} | " +
                $"{(_simulation.IsPaused ? "Paused" : "Running")}";
        }

        private void HandleSimulationInput()
        {
            if (_simulation is null)
                return;

            if (KeyboardState.IsKeyPressed(Keys.Space) || KeyboardState.IsKeyPressed(Keys.P))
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
            if (_simulation is null || _configuration is null)
                return;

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

        private void ToggleMenu()
        {
            if (_simulation is null || _configuration is null)
                return;

            _isMenuOpen = !_isMenuOpen;

            if (_isMenuOpen)
            {
                _wasSimulationPaused = _simulation.IsPaused;

                _simulation.Pause();

                CursorState = CursorState.Normal;
            }
            else
            {
                if (!_wasSimulationPaused && _simulation.IsPaused)
                {
                    _simulation.TogglePause();
                }

                CursorState = CursorState.Grabbed;
            }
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

            if (KeyboardState.IsKeyDown(Keys.E))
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

            _imguiController?.Dispose();

            base.OnUnload();
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);

            GL.Viewport(
                0,
                0,
                FramebufferSize.X,
                FramebufferSize.Y
            );

            _imguiController?.Resize(
                ClientSize.X,
                ClientSize.Y
            );
        }

        protected override void OnTextInput(TextInputEventArgs e)
        {
            base.OnTextInput(e);

            _imguiController?.AddInputCharacter(
                (uint)e.Unicode
            );
        }

        private void OpenSimulationDialog()
        {
            using Forms.OpenFileDialog dialog = new()
            {
                Title = "Open simulation",
                Filter = "Simulation files (*.json)|*.json",
                CheckFileExists = true,
                Multiselect = false,
                RestoreDirectory = true
            };

            if (dialog.ShowDialog() != Forms.DialogResult.OK)
                return;

            try
            {
                LoadSimulation(dialog.FileName);
            }
            catch (Exception exception)
            {
                Forms.MessageBox.Show(
                    exception.Message,
                    "Unable to load simulation",
                    Forms.MessageBoxButtons.OK,
                    Forms.MessageBoxIcon.Error
                );
            }
        }

        private void LoadSimulation(string filePath)
        {
            SimulationConfiguration configuration =
                SimulationLoader.Load(filePath);

            SimulationController simulation =
                SimulationFactory.Create(
                    configuration,
                    _meshLibrary
                );

            _simulation?.Clear();

            _configuration = configuration;
            _simulation = simulation;

            _isMenuOpen = false;
            _wasSimulationPaused = false;

            CursorState = CursorState.Grabbed;

            Title = configuration.Name;
        }
    }
}
