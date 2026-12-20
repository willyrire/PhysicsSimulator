using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using PhysicsSimulator.Rendering.Meshes;
using PhysicsSimulator.Rendering.Cameras;
using PhysicsSimulator.Rendering.Shaders;
using PhysicsSimulator.Rendering.Geometry;
using PhysicsSimulator.Rendering.Lighting;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace PhysicsSimulator.Rendering.Windows
{
    public class SimulationWindow : GameWindow
    {
        private Shader _shader = null!;
        private Mesh _mesh = null!;
        private float _rotation = 0f;
        private Shader _lightingShader = null!;

        private readonly DirectionalLight _light = new(
            new Vector3(-1f, -1f, -0.5f)
        );

        private Mesh _grid = null!;

        private Mesh _axisX = null!;
        private Mesh _axisY = null!;
        private Mesh _axisZ = null!;

        private readonly Camera _camera = new Camera(
            new Vector3(0, 3, 8)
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

        uniform vec3 color;

        void main()
        {
            FragColor = vec4(color, 1.0);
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
            _mesh = new Mesh(
                CubeGeometry.GenerateWithNormals(1f)
            );
            _lightingShader = new Shader(
                LightingShaderSource.Vertex,
                LightingShaderSource.Fragment
            );

            _grid = new Mesh(
                GridGeometry.Generate(50, 1f),
                PrimitiveType.Lines
            );

            _axisX = new Mesh(
                AxisGeometry.GenerateX(50f),
                PrimitiveType.Lines
            );

            _axisY = new Mesh(
                AxisGeometry.GenerateY(50f),
                PrimitiveType.Lines
            );

            _axisZ = new Mesh(
                AxisGeometry.GenerateZ(50f),
                PrimitiveType.Lines
            );

            CursorState = CursorState.Grabbed;
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            if (ClientSize.X == 0 || ClientSize.Y == 0)
                return;

            GL.Clear(
                ClearBufferMask.ColorBufferBit |
                ClearBufferMask.DepthBufferBit
            );

            float aspectRatio =
                (float)ClientSize.X / ClientSize.Y;

            _shader.Use();

            _shader.SetMatrix4(
                "view",
                _camera.GetViewMatrix()
            );

            _shader.SetMatrix4(
                "projection",
                _camera.GetProjectionMatrix(aspectRatio)
            );

            // Grid
            DrawMesh(
                _grid,
                Matrix4.Identity,
                new Vector3(0.25f, 0.25f, 0.30f)
            );

            // X axis - Red
            DrawMesh(
                _axisX,
                Matrix4.Identity,
                new Vector3(1f, 0f, 0f)
            );

            // Y axis - Green
            DrawMesh(
                _axisY,
                Matrix4.Identity,
                new Vector3(0f, 1f, 0f)
            );

            // Z axis - Blue
            DrawMesh(
                _axisZ,
                Matrix4.Identity,
                new Vector3(0f, 0.4f, 1f)
            );

            // Cube
            Matrix4 model =
            Matrix4.CreateRotationY(_rotation) *
            Matrix4.CreateTranslation(0f, 0.5f, 0f);

            DrawLitMesh(
                _mesh,
                model,
                new Vector3(0.2f, 0.5f, 1f)
            );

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

            if (KeyboardState.IsKeyDown(Keys.E) || KeyboardState.IsKeyDown(Keys.Space))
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

            _grid?.Dispose();

            _axisX?.Dispose();
            _axisY?.Dispose();
            _axisZ?.Dispose();

            _shader?.Dispose();

            _lightingShader?.Dispose();

            base.OnUnload();
        }

        private void DrawMesh(
            Mesh mesh,
            Matrix4 model,
            Vector3 color
        )
        {
            _shader.SetMatrix4("model", model);
            _shader.SetVector3("color", color);

            mesh.Draw();
        }

        private void DrawLitMesh(
            Mesh mesh,
            Matrix4 model,
            Vector3 color
        )
        {
            _lightingShader.Use();

            float aspectRatio =
                (float)ClientSize.X / ClientSize.Y;

            _lightingShader.SetMatrix4(
                "model",
                model
            );

            _lightingShader.SetMatrix4(
                "view",
                _camera.GetViewMatrix()
            );

            _lightingShader.SetMatrix4(
                "projection",
                _camera.GetProjectionMatrix(aspectRatio)
            );

            _lightingShader.SetVector3(
                "objectColor",
                color
            );

            _lightingShader.SetVector3(
                "lightDirection",
                _light.Direction
            );

            _lightingShader.SetVector3(
                "lightColor",
                _light.Color
            );

            _lightingShader.SetFloat(
                "ambientIntensity",
                _light.AmbientIntensity
            );

            _lightingShader.SetFloat(
                "diffuseIntensity",
                _light.DiffuseIntensity
            );

            mesh.Draw();
        }
    }
}