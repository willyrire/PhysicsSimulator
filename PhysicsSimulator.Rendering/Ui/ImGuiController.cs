using ImGuiNET;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

using System.Runtime.InteropServices;
using Vector2 = System.Numerics.Vector2;

namespace PhysicsSimulator.Rendering.UI;

public sealed class ImGuiController : IDisposable
{
    private readonly IntPtr _context;

    private int _vertexArray;
    private int _vertexBuffer;
    private int _indexBuffer;

    private int _fontTexture;
    private int _shader;

    private int _projectionLocation;
    private int _textureLocation;

    private int _width;
    private int _height;

    private bool _frameBegun;
    private bool _disposed;

    public ImGuiController(int width, int height)
    {
        _width = width;
        _height = height;

        _context = ImGui.CreateContext();
        ImGui.SetCurrentContext(_context);

        ImGuiIOPtr io = ImGui.GetIO();

        io.DisplaySize = new Vector2(width, height);
        io.DisplayFramebufferScale = Vector2.One;

        string fontPath = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.Fonts
            ),
            "segoeui.ttf"
        );

        if (File.Exists(fontPath))
        {
            io.Fonts.AddFontFromFileTTF(fontPath, 22f);
        }
        else
        {
            io.Fonts.AddFontDefault();
            io.FontGlobalScale = 1.5f;
        }

        ImGuiTheme.Apply();

        ImGuiTheme.Apply();

        CreateDeviceResources();
        CreateFontTexture();
    }

    private void CreateDeviceResources()
    {
        _vertexArray = GL.GenVertexArray();
        _vertexBuffer = GL.GenBuffer();
        _indexBuffer = GL.GenBuffer();

        GL.GetInteger(
            GetPName.VertexArrayBinding,
            out int previousVertexArray
        );

        GL.GetInteger(
            GetPName.ArrayBufferBinding,
            out int previousArrayBuffer
        );

        GL.BindVertexArray(_vertexArray);

        GL.BindBuffer(
            BufferTarget.ArrayBuffer,
            _vertexBuffer
        );

        GL.BindBuffer(
            BufferTarget.ElementArrayBuffer,
            _indexBuffer
        );

        int stride = Marshal.SizeOf<ImDrawVert>();

        GL.EnableVertexAttribArray(0);
        GL.EnableVertexAttribArray(1);
        GL.EnableVertexAttribArray(2);

        GL.VertexAttribPointer(
            0, 2,
            VertexAttribPointerType.Float,
            false, stride, 0
        );

        GL.VertexAttribPointer(
            1, 2,
            VertexAttribPointerType.Float,
            false, stride, 8
        );

        GL.VertexAttribPointer(
            2, 4,
            VertexAttribPointerType.UnsignedByte,
            true, stride, 16
        );

        GL.BindVertexArray(previousVertexArray);

        GL.BindBuffer(
            BufferTarget.ArrayBuffer,
            previousArrayBuffer
        );

        CreateShader();
    }

    private void CreateShader()
    {
        const string vertexSource = """
            #version 330 core

            layout(location = 0) in vec2 aPosition;
            layout(location = 1) in vec2 aUV;
            layout(location = 2) in vec4 aColor;

            uniform mat4 uProjection;

            out vec2 vUV;
            out vec4 vColor;

            void main()
            {
                vUV = aUV;
                vColor = aColor;

                gl_Position = uProjection *
                    vec4(aPosition, 0.0, 1.0);
            }
            """;

        const string fragmentSource = """
            #version 330 core

            in vec2 vUV;
            in vec4 vColor;

            uniform sampler2D uTexture;

            out vec4 FragColor;

            void main()
            {
                FragColor = vColor *
                    texture(uTexture, vUV);
            }
            """;

        int vertex = CompileShader(
            ShaderType.VertexShader,
            vertexSource
        );

        int fragment = CompileShader(
            ShaderType.FragmentShader,
            fragmentSource
        );

        _shader = GL.CreateProgram();

        GL.AttachShader(_shader, vertex);
        GL.AttachShader(_shader, fragment);

        GL.LinkProgram(_shader);

        GL.GetProgram(
            _shader,
            GetProgramParameterName.LinkStatus,
            out int success
        );

        string log = GL.GetProgramInfoLog(_shader);

        GL.DetachShader(_shader, vertex);
        GL.DetachShader(_shader, fragment);

        GL.DeleteShader(vertex);
        GL.DeleteShader(fragment);

        if (success == 0)
        {
            GL.DeleteProgram(_shader);

            throw new InvalidOperationException(log);
        }

        _projectionLocation = GL.GetUniformLocation(
            _shader,
            "uProjection"
        );

        _textureLocation = GL.GetUniformLocation(
            _shader,
            "uTexture"
        );
    }

    private static int CompileShader(
        ShaderType type,
        string source)
    {
        int shader = GL.CreateShader(type);

        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);

        GL.GetShader(
            shader,
            ShaderParameter.CompileStatus,
            out int success
        );

        if (success == 0)
        {
            string log = GL.GetShaderInfoLog(shader);

            GL.DeleteShader(shader);

            throw new InvalidOperationException(log);
        }

        return shader;
    }

    private void CreateFontTexture()
    {
        ImGuiIOPtr io = ImGui.GetIO();

        io.Fonts.GetTexDataAsRGBA32(
            out IntPtr pixels,
            out int width,
            out int height,
            out int bytesPerPixel
        );

        GL.GetInteger(
            GetPName.TextureBinding2D,
            out int previousTexture
        );

        _fontTexture = GL.GenTexture();

        GL.BindTexture(
            TextureTarget.Texture2D,
            _fontTexture
        );

        GL.TexImage2D(
            TextureTarget.Texture2D,
            0,
            PixelInternalFormat.Rgba,
            width,
            height,
            0,
            PixelFormat.Rgba,
            PixelType.UnsignedByte,
            pixels
        );

        GL.TexParameter(
            TextureTarget.Texture2D,
            TextureParameterName.TextureMinFilter,
            (int)TextureMinFilter.Linear
        );

        GL.TexParameter(
            TextureTarget.Texture2D,
            TextureParameterName.TextureMagFilter,
            (int)TextureMagFilter.Linear
        );

        io.Fonts.SetTexID((IntPtr)_fontTexture);
        io.Fonts.ClearTexData();

        GL.BindTexture(
            TextureTarget.Texture2D,
            previousTexture
        );
    }

    public void Update(
        GameWindow window,
        float deltaTime)
    {
        ImGui.SetCurrentContext(_context);

        if (_frameBegun)
        {
            ImGui.EndFrame();
        }

        ImGuiIOPtr io = ImGui.GetIO();

        io.DisplaySize = new Vector2(_width, _height);

        io.DisplayFramebufferScale = new Vector2(
            window.FramebufferSize.X /
                (float)Math.Max(1, _width),
            window.FramebufferSize.Y /
                (float)Math.Max(1, _height)
        );

        io.DeltaTime = Math.Max(deltaTime, 0.000001f);

        UpdateInput(window);

        ImGui.NewFrame();

        _frameBegun = true;
    }

    private static void UpdateInput(GameWindow window)
    {
        ImGuiIOPtr io = ImGui.GetIO();

        var mouse = window.MouseState;
        var keyboard = window.KeyboardState;

        io.AddMousePosEvent(
            mouse.Position.X,
            mouse.Position.Y
        );

        io.AddMouseButtonEvent(
            0,
            mouse.IsButtonDown(MouseButton.Left)
        );

        io.AddMouseButtonEvent(
            1,
            mouse.IsButtonDown(MouseButton.Right)
        );

        io.AddMouseButtonEvent(
            2,
            mouse.IsButtonDown(MouseButton.Middle)
        );

        io.AddMouseWheelEvent(
            mouse.ScrollDelta.X,
            mouse.ScrollDelta.Y
        );

        foreach (Keys key in Enum.GetValues<Keys>())
        {
            ImGuiKey mapped = MapKey(key);

            if (mapped == ImGuiKey.None)
                continue;

            io.AddKeyEvent(
                mapped,
                keyboard.IsKeyDown(key)
            );
        }

        io.AddKeyEvent(
            ImGuiKey.ModCtrl,
            keyboard.IsKeyDown(Keys.LeftControl) ||
            keyboard.IsKeyDown(Keys.RightControl)
        );

        io.AddKeyEvent(
            ImGuiKey.ModShift,
            keyboard.IsKeyDown(Keys.LeftShift) ||
            keyboard.IsKeyDown(Keys.RightShift)
        );

        io.AddKeyEvent(
            ImGuiKey.ModAlt,
            keyboard.IsKeyDown(Keys.LeftAlt) ||
            keyboard.IsKeyDown(Keys.RightAlt)
        );

        io.AddKeyEvent(
            ImGuiKey.ModSuper,
            keyboard.IsKeyDown(Keys.LeftSuper) ||
            keyboard.IsKeyDown(Keys.RightSuper)
        );
    }

    private static ImGuiKey MapKey(Keys key)
    {
        if (key >= Keys.A && key <= Keys.Z)
        {
            return (ImGuiKey)(
                (int)ImGuiKey.A +
                (int)key -
                (int)Keys.A
            );
        }

        if (key >= Keys.D0 && key <= Keys.D9)
        {
            return (ImGuiKey)(
                (int)ImGuiKey._0 +
                (int)key -
                (int)Keys.D0
            );
        }

        return key switch
        {
            Keys.Tab => ImGuiKey.Tab,
            Keys.Left => ImGuiKey.LeftArrow,
            Keys.Right => ImGuiKey.RightArrow,
            Keys.Up => ImGuiKey.UpArrow,
            Keys.Down => ImGuiKey.DownArrow,

            Keys.PageUp => ImGuiKey.PageUp,
            Keys.PageDown => ImGuiKey.PageDown,

            Keys.Home => ImGuiKey.Home,
            Keys.End => ImGuiKey.End,

            Keys.Insert => ImGuiKey.Insert,
            Keys.Delete => ImGuiKey.Delete,
            Keys.Backspace => ImGuiKey.Backspace,

            Keys.Space => ImGuiKey.Space,
            Keys.Enter => ImGuiKey.Enter,
            Keys.Escape => ImGuiKey.Escape,

            Keys.LeftControl => ImGuiKey.LeftCtrl,
            Keys.RightControl => ImGuiKey.RightCtrl,

            Keys.LeftShift => ImGuiKey.LeftShift,
            Keys.RightShift => ImGuiKey.RightShift,

            Keys.LeftAlt => ImGuiKey.LeftAlt,
            Keys.RightAlt => ImGuiKey.RightAlt,

            _ => ImGuiKey.None
        };
    }

    public void AddInputCharacter(uint character)
    {
        ImGui.SetCurrentContext(_context);

        ImGui.GetIO().AddInputCharacter(character);
    }

    public void Render()
    {
        ImGui.SetCurrentContext(_context);

        if (!_frameBegun)
            return;

        _frameBegun = false;

        ImGui.Render();

        RenderDrawData(ImGui.GetDrawData());
    }

    private void RenderDrawData(ImDrawDataPtr drawData)
    {
        int framebufferWidth = (int)(
            drawData.DisplaySize.X *
            drawData.FramebufferScale.X
        );

        int framebufferHeight = (int)(
            drawData.DisplaySize.Y *
            drawData.FramebufferScale.Y
        );

        if (framebufferWidth <= 0 ||
            framebufferHeight <= 0 ||
            drawData.CmdListsCount == 0)
        {
            return;
        }

        // Save the current OpenGL state.

        GL.GetInteger(
            GetPName.CurrentProgram,
            out int previousProgram
        );

        GL.GetInteger(
            GetPName.VertexArrayBinding,
            out int previousVertexArray
        );

        GL.GetInteger(
            GetPName.ArrayBufferBinding,
            out int previousArrayBuffer
        );

        GL.GetInteger(
            GetPName.ActiveTexture,
            out int previousActiveTexture
        );

        GL.ActiveTexture(TextureUnit.Texture0);

        GL.GetInteger(
            GetPName.TextureBinding2D,
            out int previousTexture
        );

        GL.GetInteger(
            GetPName.BlendSrcRgb,
            out int previousBlendSrcRgb
        );

        GL.GetInteger(
            GetPName.BlendDstRgb,
            out int previousBlendDstRgb
        );

        GL.GetInteger(
            GetPName.BlendSrcAlpha,
            out int previousBlendSrcAlpha
        );

        GL.GetInteger(
            GetPName.BlendDstAlpha,
            out int previousBlendDstAlpha
        );

        GL.GetInteger(
            GetPName.BlendEquationRgb,
            out int previousBlendEquationRgb
        );

        GL.GetInteger(
            GetPName.BlendEquationAlpha,
            out int previousBlendEquationAlpha
        );

        int[] previousViewport = new int[4];
        int[] previousScissor = new int[4];

        GL.GetInteger(
            GetPName.Viewport,
            previousViewport
        );

        GL.GetInteger(
            GetPName.ScissorBox,
            previousScissor
        );

        bool previousBlend =
            GL.IsEnabled(EnableCap.Blend);

        bool previousDepth =
            GL.IsEnabled(EnableCap.DepthTest);

        bool previousCull =
            GL.IsEnabled(EnableCap.CullFace);

        bool previousScissorTest =
            GL.IsEnabled(EnableCap.ScissorTest);

        try
        {
            GL.Enable(EnableCap.Blend);

            GL.BlendEquation(
                BlendEquationMode.FuncAdd
            );

            GL.BlendFuncSeparate(
                BlendingFactorSrc.SrcAlpha,
                BlendingFactorDest.OneMinusSrcAlpha,
                BlendingFactorSrc.One,
                BlendingFactorDest.OneMinusSrcAlpha
            );

            GL.Disable(EnableCap.DepthTest);
            GL.Disable(EnableCap.CullFace);
            GL.Enable(EnableCap.ScissorTest);

            GL.Viewport(
                0, 0,
                framebufferWidth,
                framebufferHeight
            );

            GL.UseProgram(_shader);
            GL.Uniform1(_textureLocation, 0);

            float left = drawData.DisplayPos.X;

            float right = left +
                drawData.DisplaySize.X;

            float top = drawData.DisplayPos.Y;

            float bottom = top +
                drawData.DisplaySize.Y;

            var projection =
                OpenTK.Mathematics.Matrix4
                    .CreateOrthographicOffCenter(
                        left,
                        right,
                        bottom,
                        top,
                        -1f,
                        1f
                    );

            GL.UniformMatrix4(
                _projectionLocation,
                false,
                ref projection
            );

            GL.BindVertexArray(_vertexArray);

            for (int n = 0;
                 n < drawData.CmdListsCount;
                 n++)
            {
                ImDrawListPtr list =
                    drawData.CmdLists[n];

                GL.BindBuffer(
                    BufferTarget.ArrayBuffer,
                    _vertexBuffer
                );

                GL.BufferData(
                    BufferTarget.ArrayBuffer,
                    list.VtxBuffer.Size *
                        Marshal.SizeOf<ImDrawVert>(),
                    list.VtxBuffer.Data,
                    BufferUsageHint.StreamDraw
                );

                GL.BindBuffer(
                    BufferTarget.ElementArrayBuffer,
                    _indexBuffer
                );

                GL.BufferData(
                    BufferTarget.ElementArrayBuffer,
                    list.IdxBuffer.Size * sizeof(ushort),
                    list.IdxBuffer.Data,
                    BufferUsageHint.StreamDraw
                );

                for (int i = 0;
                     i < list.CmdBuffer.Size;
                     i++)
                {
                    ImDrawCmdPtr command =
                        list.CmdBuffer[i];

                    if (command.UserCallback != IntPtr.Zero)
                        continue;

                    float clipLeft =
                        (command.ClipRect.X -
                         drawData.DisplayPos.X) *
                        drawData.FramebufferScale.X;

                    float clipTop =
                        (command.ClipRect.Y -
                         drawData.DisplayPos.Y) *
                        drawData.FramebufferScale.Y;

                    float clipRight =
                        (command.ClipRect.Z -
                         drawData.DisplayPos.X) *
                        drawData.FramebufferScale.X;

                    float clipBottom =
                        (command.ClipRect.W -
                         drawData.DisplayPos.Y) *
                        drawData.FramebufferScale.Y;

                    clipLeft = Math.Max(0, clipLeft);
                    clipTop = Math.Max(0, clipTop);

                    clipRight = Math.Min(
                        framebufferWidth,
                        clipRight
                    );

                    clipBottom = Math.Min(
                        framebufferHeight,
                        clipBottom
                    );

                    if (clipRight <= clipLeft ||
                        clipBottom <= clipTop)
                    {
                        continue;
                    }

                    GL.Scissor(
                        (int)clipLeft,
                        (int)(framebufferHeight - clipBottom),
                        (int)(clipRight - clipLeft),
                        (int)(clipBottom - clipTop)
                    );

                    GL.BindTexture(
                        TextureTarget.Texture2D,
                        (int)command.TextureId
                    );

                    GL.DrawElementsBaseVertex(
                        PrimitiveType.Triangles,
                        (int)command.ElemCount,
                        DrawElementsType.UnsignedShort,
                        (IntPtr)(
                            command.IdxOffset *
                            sizeof(ushort)
                        ),
                        (int)command.VtxOffset
                    );
                }
            }
        }
        finally
        {
            // Restore the previous OpenGL state.

            GL.UseProgram(previousProgram);

            GL.BindVertexArray(previousVertexArray);

            GL.BindBuffer(
                BufferTarget.ArrayBuffer,
                previousArrayBuffer
            );

            GL.BindTexture(
                TextureTarget.Texture2D,
                previousTexture
            );

            GL.ActiveTexture(
                (TextureUnit)previousActiveTexture
            );

            GL.BlendEquationSeparate(
                (BlendEquationMode)previousBlendEquationRgb,
                (BlendEquationMode)previousBlendEquationAlpha
            );

            GL.BlendFuncSeparate(
                (BlendingFactorSrc)previousBlendSrcRgb,
                (BlendingFactorDest)previousBlendDstRgb,
                (BlendingFactorSrc)previousBlendSrcAlpha,
                (BlendingFactorDest)previousBlendDstAlpha
            );

            RestoreCapability(
                EnableCap.Blend,
                previousBlend
            );

            RestoreCapability(
                EnableCap.DepthTest,
                previousDepth
            );

            RestoreCapability(
                EnableCap.CullFace,
                previousCull
            );

            RestoreCapability(
                EnableCap.ScissorTest,
                previousScissorTest
            );

            GL.Viewport(
                previousViewport[0],
                previousViewport[1],
                previousViewport[2],
                previousViewport[3]
            );

            GL.Scissor(
                previousScissor[0],
                previousScissor[1],
                previousScissor[2],
                previousScissor[3]
            );
        }
    }

    private static void RestoreCapability(
        EnableCap capability,
        bool enabled)
    {
        if (enabled)
            GL.Enable(capability);
        else
            GL.Disable(capability);
    }

    public void Resize(int width, int height)
    {
        _width = width;
        _height = height;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        ImGui.SetCurrentContext(_context);

        if (_frameBegun)
        {
            ImGui.EndFrame();
            _frameBegun = false;
        }

        GL.DeleteBuffer(_vertexBuffer);
        GL.DeleteBuffer(_indexBuffer);
        GL.DeleteVertexArray(_vertexArray);

        GL.DeleteTexture(_fontTexture);
        GL.DeleteProgram(_shader);

        ImGui.DestroyContext(_context);
    }
}