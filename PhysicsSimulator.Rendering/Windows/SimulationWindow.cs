using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

using PhysicsSimulator.Rendering.Cameras;
using PhysicsSimulator.Rendering.Geometry;
using PhysicsSimulator.Rendering.Meshes;
using PhysicsSimulator.Rendering.Renderers;
using PhysicsSimulator.Rendering.Scene;

using RenderScene = PhysicsSimulator.Rendering.Scene.Scene;

namespace PhysicsSimulator.Rendering.Windows
{
    public class SimulationWindow : GameWindow
    {
        private Renderer _renderer = null!;

        private readonly RenderScene _scene = new();

        private readonly MeshLibrary _meshLibrary = new();

        private readonly Camera _camera = new(
            new Vector3(0, 3, 8)
        );

        public SimulationWindow(
            GameWindowSettings gameSettings,
            NativeWindowSettings windowSettings
        ) : base(gameSettings, windowSettings)
        {
        }

        // ==========================================
        // Initialization
        // ==========================================

        protected override void OnLoad()
        {
            base.OnLoad();

            VSync = VSyncMode.On;

            _renderer = new Renderer();

            _renderer.Resize(
                FramebufferSize.X,
                FramebufferSize.Y
            );

            InitializeScene();

            CursorState = CursorState.Grabbed;
        }

        private void InitializeScene()
        {
            Mesh cubeMesh = _meshLibrary.GetOrCreate(
                "cube",
                () => new Mesh(
                    CubeGeometry.GenerateWithNormals(1f)
                )
            );

            Mesh sphereMesh = _meshLibrary.GetOrCreate(
                "sphere",
                () => new Mesh(
                    SphereGeometry.Generate(1f, 32, 64)
                )
            );

            _scene.AddObject(
                new RenderObject("Cube", cubeMesh)
                {
                    Position = new Vector3(0f, 0.5f, 0f),
                    Color = new Vector3(0.2f, 0.5f, 1f)
                }
            );

            _scene.AddObject(
                new RenderObject("Sphere", sphereMesh)
                {
                    Position = new Vector3(3f, 1f, 0f),
                    Color = new Vector3(0.9f, 0.4f, 0.15f)
                }
            );

            _scene.AddObject(
                new RenderObject("Large Sphere", sphereMesh)
                {
                    Position = new Vector3(-4f, 2f, 0f),
                    Scale = new Vector3(2f),
                    Color = new Vector3(0.2f, 0.8f, 0.3f)
                }
            );
        }

        // ==========================================
        // Rendering
        // ==========================================

        protected override void OnRenderFrame(
            FrameEventArgs args
        )
        {
            base.OnRenderFrame(args);

            if (FramebufferSize.X <= 0 ||
                FramebufferSize.Y <= 0)
                return;

            _renderer.Render(
                _scene,
                _camera,
                FramebufferSize.X,
                FramebufferSize.Y
            );

            SwapBuffers();
        }

        // ==========================================
        // Update
        // ==========================================

        protected override void OnUpdateFrame(
            FrameEventArgs args
        )
        {
            base.OnUpdateFrame(args);

            if (!IsFocused)
                return;

            if (!HandleCursor())
                return;

            UpdateCamera((float)args.Time);

            HandleSceneInput();
            HandleRenderingInput();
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

        // ==========================================
        // Scene controls
        // ==========================================

        private void HandleSceneInput()
        {
            if (KeyboardState.IsKeyPressed(Keys.F))
                SpawnObject("sphere", "Sphere");

            if (KeyboardState.IsKeyPressed(Keys.G))
                SpawnObject("cube", "Cube");

            if (KeyboardState.IsKeyPressed(Keys.Delete))
            {
                _scene.Clear();

                Console.WriteLine("Scene cleared.");
            }
        }

        private void SpawnObject(
            string meshKey,
            string name
        )
        {
            Mesh mesh = _meshLibrary.Get(meshKey);

            RenderObject obj = new(
                $"{name} {_scene.Count + 1}",
                mesh
            )
            {
                Position =
                    _camera.Position +
                    _camera.Front * 5f,

                Color = new Vector3(
                    Random.Shared.NextSingle(),
                    Random.Shared.NextSingle(),
                    Random.Shared.NextSingle()
                )
            };

            _scene.AddObject(obj);

            Console.WriteLine(
                $"Objects: {_scene.Count} | " +
                $"Meshes: {_meshLibrary.Count}"
            );
        }

        // ==========================================
        // Rendering controls
        // ==========================================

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

        // ==========================================
        // Window lifecycle
        // ==========================================

        protected override void OnFramebufferResize(
            FramebufferResizeEventArgs e
        )
        {
            base.OnFramebufferResize(e);

            _renderer?.Resize(e.Width, e.Height);
        }

        protected override void OnUnload()
        {
            _scene.Clear();

            _renderer?.Dispose();

            _meshLibrary.Dispose();

            base.OnUnload();
        }
    }
}
