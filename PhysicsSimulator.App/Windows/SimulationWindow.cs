using Forms = System.Windows.Forms;

using OpenTK.Mathematics;

using OpenTK.Graphics.OpenGL4;

using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

using PhysicsSimulator.Rendering.UI;
using PhysicsSimulator.Rendering.Meshes;
using PhysicsSimulator.Rendering.Cameras;
using PhysicsSimulator.Rendering.Renderers;
using PhysicsSimulator.Rendering.Visualization;
using PhysicsSimulator.Rendering.Visualization.Trails;
using PhysicsSimulator.Rendering.Visualization.Vectors;

using PhysicsSimulator.Simulation;
using PhysicsSimulator.Mathematics;

using PhysicsSimulator.Configuration;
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
        private bool _openSimulationRequested = false;
        private bool HasSimulation => _simulation is not null;
        private readonly PauseMenu _pauseMenu = new();

        private Renderer _renderer = null!;
        private TrailRenderer _trailRenderer = null!;
        private VectorRenderer _vectorRenderer = null!;
        private readonly VisualizationSettings _visualizationSettings = new();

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

            WindowState = WindowState.Maximized;
            VSync = VSyncMode.On;

            _renderer = new Renderer();
            _trailRenderer = new TrailRenderer();
            _vectorRenderer = new VectorRenderer();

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

            _pauseMenu.OpenSimulationRequested += RequestOpenSimulation;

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

        private void RequestOpenSimulation()
        {
            _openSimulationRequested = true;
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

                RenderVisualizations();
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

            if (WindowState == WindowState.Normal)
                WindowState = WindowState.Maximized;

            // Process pending requests before checking the simulation.
            if (_openSimulationRequested)
            {
                _openSimulationRequested = false;

                OpenSimulationDialog();

                return;
            }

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
                    HandleVisualizationInput();

                    UpdateCamera((float)args.Time);
                }
            }

            if (!_isMenuOpen)
            {
                _simulation.Update(args.Time);
            }

            Title =
                $"{_configuration.Name} | " +
                $"Time: {_simulation.ElapsedTime.Seconds:E3} s | " +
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

        private void HandleVisualizationInput()
        {
            VisualizationSettings settings = _visualizationSettings;

            if (KeyboardState.IsKeyPressed(Keys.D1))
                settings.ShowTrails = !settings.ShowTrails;

            if (KeyboardState.IsKeyPressed(Keys.D2))
                settings.ShowVelocityVectors = !settings.ShowVelocityVectors;

            if (KeyboardState.IsKeyPressed(Keys.D3))
                settings.ShowAccelerationVectors = !settings.ShowAccelerationVectors;

            if (KeyboardState.IsKeyPressed(Keys.D4))
                settings.ShowForceVectors = !settings.ShowForceVectors;

            if (KeyboardState.IsKeyPressed(Keys.D5))
                settings.ShowElectricField = !settings.ShowElectricField;

            if (KeyboardState.IsKeyPressed(Keys.D6))
                settings.ShowMagneticField = !settings.ShowMagneticField;

            if (KeyboardState.IsKeyPressed(Keys.D7))
                settings.ShowElectricFieldLines = !settings.ShowElectricFieldLines;

            if (KeyboardState.IsKeyPressed(Keys.D8))
                settings.ShowMagneticFieldLines = !settings.ShowMagneticFieldLines;

            if (KeyboardState.IsKeyPressed(Keys.D9))
                settings.ShowBodyInspector = !settings.ShowBodyInspector;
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

            _trailRenderer?.Dispose();

            _renderer?.Dispose();

            _vectorRenderer?.Dispose();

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

        private void RenderVisualizations()
        {
            if (_simulation is null)
                return;

            float aspectRatio =
                (float)FramebufferSize.X / FramebufferSize.Y;

            Matrix4 view = _camera.GetViewMatrix();

            Matrix4 projection =
                _camera.GetProjectionMatrix(aspectRatio);

            VisualizationSettings settings = _visualizationSettings;

            _vectorRenderer.Begin();

            foreach (SimulationObject obj in _simulation.Objects)
            {
                if (!obj.RenderObject.IsVisible)
                    continue;

                Vector3 origin = obj.RenderObject.Position;

                if (settings.ShowTrails)
                {
                    _trailRenderer.Render(
                        obj.Trail,
                        obj.RenderObject.Color,
                        view,
                        projection
                    );
                }

                if (settings.ShowVelocityVectors)
                {
                    AddVisualizationVector(
                        origin,
                        obj.Body.Velocity.MetersPerSecond,
                        settings.VelocityScale,
                        new Vector3(0.25f, 0.55f, 1.0f)
                    );
                }

                if (settings.ShowAccelerationVectors)
                {
                    AddVisualizationVector(
                        origin,
                        obj.Body.Acceleration.MetersPerSecondSquared,
                        settings.AccelerationScale,
                        new Vector3(1.0f, 0.6f, 0.2f)
                    );
                }

                if (settings.ShowForceVectors)
                {
                    AddVisualizationVector(
                        origin,
                        obj.Body.NetForce.Newtons,
                        settings.ForceScale,
                        new Vector3(1.0f, 0.25f, 0.25f)
                    );
                }
            }

            _vectorRenderer.Render(view, projection);
        }

        private void AddVisualizationVector(
            Vector3 origin,
            Vector3D vector,
            VectorScaleSettings settings,
            Vector3 color)
        {
            Vector3 scaledVector = VectorScaler.Scale(
                vector.X,
                vector.Y,
                vector.Z,
                settings
            );

            _vectorRenderer.Add(
                origin,
                scaledVector,
                color
            );
        }
    }
}
