using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;

using PhysicsSimulator.Rendering.Scene;
using PhysicsSimulator.Rendering.Meshes;
using PhysicsSimulator.Rendering.Shaders;
using PhysicsSimulator.Rendering.Cameras;
using PhysicsSimulator.Rendering.Textures;
using PhysicsSimulator.Rendering.Geometry;
using PhysicsSimulator.Rendering.Lighting;

using RenderScene = PhysicsSimulator.Rendering.Scene.Scene;

namespace PhysicsSimulator.Rendering.Renderers
{
    public sealed class Renderer : IDisposable
    {
        private readonly TextureManager _textureManager;

        private readonly Shader _unlitShader;
        private readonly Shader _lightingShader;

        private readonly Mesh _grid;

        private readonly Mesh _axisX;
        private readonly Mesh _axisY;
        private readonly Mesh _axisZ;

        private bool _disposed;

        public RenderSettings Settings { get; }

        public DirectionalLight Light { get; }

        public Renderer(RenderSettings? settings = null)
        {
            _textureManager = new TextureManager();

            Settings = settings ?? new RenderSettings();

            Light = new DirectionalLight(
                new Vector3(-1f, -1f, -0.5f)
            );

            GL.Enable(EnableCap.DepthTest);

            _unlitShader = new Shader(
                UnlitShaderSource.Vertex,
                UnlitShaderSource.Fragment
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
        }

        public void Render(
            RenderScene scene,
            Camera camera,
            int width,
            int height
        )
        {
            ObjectDisposedException.ThrowIf(
                _disposed, this
            );

            ArgumentNullException.ThrowIfNull(scene);
            ArgumentNullException.ThrowIfNull(camera);

            if (width <= 0 || height <= 0)
                return;

            GL.ClearColor(
                Settings.BackgroundColor.X,
                Settings.BackgroundColor.Y,
                Settings.BackgroundColor.Z,
                1f
            );

            GL.Clear(
                ClearBufferMask.ColorBufferBit |
                ClearBufferMask.DepthBufferBit
            );

            float aspectRatio = (float)width / height;

            Matrix4 view = camera.GetViewMatrix();

            Matrix4 projection =
                camera.GetProjectionMatrix(aspectRatio);

            _textureManager.Update();

            RenderEnvironment(view, projection);
            RenderObjects(scene, view, projection);
        }

        private void RenderEnvironment(
            Matrix4 view,
            Matrix4 projection
        )
        {
            if (!Settings.ShowGrid && !Settings.ShowAxes)
                return;

            _unlitShader.Use();

            _unlitShader.SetMatrix4("view", view);

            _unlitShader.SetMatrix4(
                "projection",
                projection
            );

            if (Settings.ShowGrid)
            {
                DrawUnlitMesh(
                    _grid,
                    Matrix4.Identity,
                    Settings.GridColor
                );
            }

            if (Settings.ShowAxes)
            {
                DrawUnlitMesh(
                    _axisX,
                    Matrix4.Identity,
                    new Vector3(1f, 0f, 0f)
                );

                DrawUnlitMesh(
                    _axisY,
                    Matrix4.Identity,
                    new Vector3(0f, 1f, 0f)
                );

                DrawUnlitMesh(
                    _axisZ,
                    Matrix4.Identity,
                    new Vector3(0f, 0.4f, 1f)
                );
            }
        }

        private void RenderObjects(
            RenderScene scene,
            Matrix4 view,
            Matrix4 projection
        )
        {
            _lightingShader.Use();

            _lightingShader.SetMatrix4("view", view);

            _lightingShader.SetMatrix4(
                "projection",
                projection
            );

            _lightingShader.SetVector3(
                "lightDirection",
                Light.Direction
            );

            _lightingShader.SetVector3(
                "lightColor",
                Light.Color
            );

            _lightingShader.SetFloat(
                "ambientIntensity",
                Light.AmbientIntensity
            );

            _lightingShader.SetFloat(
                "diffuseIntensity",
                Light.DiffuseIntensity
            );

            GL.PolygonMode(
                MaterialFace.FrontAndBack,
                Settings.Wireframe
                    ? PolygonMode.Line
                    : PolygonMode.Fill
            );

            try
            {
                foreach (RenderObject obj in scene.Objects)
                {
                    if (!obj.IsVisible)
                        continue;

                    DrawLitMesh(obj);
                }
            }
            finally
            {
                GL.PolygonMode(
                    MaterialFace.FrontAndBack,
                    PolygonMode.Fill
                );
            }
        }

        private void DrawUnlitMesh(
            Mesh mesh,
            Matrix4 model,
            Vector3 color
        )
        {
            _unlitShader.SetMatrix4("model", model);
            _unlitShader.SetVector3("color", color);

            mesh.Draw();
        }

        private void DrawLitMesh(RenderObject obj)
        {
            _lightingShader.SetMatrix4(
                "model",
                obj.GetModelMatrix()
            );

            _lightingShader.SetVector3(
                "objectColor",
                obj.Color
            );

            Texture2D? texture =
                _textureManager.GetOrRequest(
                    obj.TextureUrl
                );

            _lightingShader.SetInt(
                "hasTexture",
                texture is not null ? 1 : 0
            );

            _lightingShader.SetInt(
                "diffuseTexture",
                0
            );

            if (texture is not null)
            {
                texture.Bind(TextureUnit.Texture0);
            }
            else
            {
                GL.ActiveTexture(TextureUnit.Texture0);

                GL.BindTexture(
                    TextureTarget.Texture2D,
                    0
                );
            }

            obj.Mesh.Draw();
        }

        public void Resize(int width, int height)
        {
            ObjectDisposedException.ThrowIf(
                _disposed, this
            );

            GL.Viewport(0, 0, width, height);
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _grid.Dispose();

            _axisX.Dispose();
            _axisY.Dispose();
            _axisZ.Dispose();

            _textureManager.Dispose();
            _unlitShader.Dispose();
            _lightingShader.Dispose();

            _disposed = true;
        }
    }
}
