using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using PhysicsSimulator.Rendering.Meshes;
using PhysicsSimulator.Rendering.Cameras;
using PhysicsSimulator.Rendering.Shaders;
using PhysicsSimulator.Rendering.Geometry;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace PhysicsSimulator.Rendering.Windows
{
    public class SimulationWindow : GameWindow
    {
        private Shader _shader = null!;
        private Mesh _mesh = null!;
        private float _rotation = 0f;

        private readonly Camera _camera = new Camera(
            new Vector3(0, 0, 3)
        );

        private const string VertexSource = """
        #version 330 core

        layout (location = 0) in vec3 aPosition;

        uniform mat4 model;
        uniform mat4 view;
        uniform mat4 projection;

        void main()
        {
            gl_Position = projection * view * model
                        * vec4(aPosition, 1.0);
        }
        """;

        private const string FragmentSource = """
        #version 330 core

        out vec4 FragColor;

        void main()
        {
            FragColor = vec4(0.2, 0.5, 1.0, 1.0);
        }
        """;

        public SimulationWindow(
            GameWindowSettings gameSettings,
            NativeWindowSettings windowSettings
        ) : base(gameSettings, windowSettings)
        {
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            GL.ClearColor(0.05f, 0.07f, 0.10f, 1.0f);
            GL.Enable(EnableCap.DepthTest);

            _shader = new Shader(VertexSource, FragmentSource);
            _mesh = new Mesh(CubeGeometry.Generate(1f));

            GL.PolygonMode(
                MaterialFace.FrontAndBack,
                PolygonMode.Line
            );

            CursorState = CursorState.Grabbed;
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            GL.Clear(
                ClearBufferMask.ColorBufferBit |
                ClearBufferMask.DepthBufferBit
            );

            if (ClientSize.Y == 0 || ClientSize.X == 0)
                return;

            float aspectRatio =
                (float)ClientSize.X / ClientSize.Y;

            _shader.Use();

            Matrix4 model = Matrix4.CreateRotationY(_rotation);

            _shader.SetMatrix4("model", model);

            _shader.SetMatrix4(
                "view",
                _camera.GetViewMatrix()
            );

            _shader.SetMatrix4(
                "projection",
                _camera.GetProjectionMatrix(aspectRatio)
            );

            _mesh.Draw();

            SwapBuffers();
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            if (!IsFocused)
                return;

            // Rotation automatique du cube
            _rotation += (float)args.Time;
            _rotation %= 2f * MathF.PI;

            // Libérer la souris
            if (KeyboardState.IsKeyPressed(Keys.Escape))
            {
                CursorState = CursorState.Normal;
                return;
            }

            // Capturer la souris
            if (CursorState != CursorState.Grabbed)
            {
                if (MouseState.IsButtonPressed(MouseButton.Left))
                {
                    CursorState = CursorState.Grabbed;
                }

                return;
            }

            // Orientation de la caméra
            _camera.Rotate(
                MouseState.Delta.X,
                MouseState.Delta.Y
            );

            float speed = _camera.MovementSpeed;

            if (KeyboardState.IsKeyDown(Keys.LeftShift))
            {
                speed *= 3f;
            }

            Vector3 movement = Vector3.Zero;

            if (KeyboardState.IsKeyDown(Keys.W))
                movement += _camera.Front;

            if (KeyboardState.IsKeyDown(Keys.S))
                movement -= _camera.Front;

            if (KeyboardState.IsKeyDown(Keys.A))
                movement -= _camera.Right;

            if (KeyboardState.IsKeyDown(Keys.D))
                movement += _camera.Right;

            if (KeyboardState.IsKeyDown(Keys.Space))
                movement += Vector3.UnitY;

            if (KeyboardState.IsKeyDown(Keys.LeftControl))
                movement -= Vector3.UnitY;

            if (movement.LengthSquared > 0)
            {
                movement = Vector3.Normalize(movement);

                _camera.Position +=
                    movement * speed * (float)args.Time;
            }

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

            // Cette partie doit être après toutes les conditions.
            if (movement.LengthSquared > 0)
            {
                movement = Vector3.Normalize(movement);

                _camera.Position +=
                    movement * speed * (float)args.Time;
            }
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);

            GL.Viewport(0, 0, e.Width, e.Height);
        }

        protected override void OnUnload()
        {
            _mesh?.Dispose();
            _shader?.Dispose();

            base.OnUnload();
        }
    }
}