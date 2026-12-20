namespace PhysicsSimulator.Rendering.Shaders
{
    public static class UnlitShaderSource
    {
        public const string Vertex = """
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

        public const string Fragment = """
        #version 330 core

        out vec4 FragColor;

        uniform vec3 color;

        void main()
        {
            FragColor = vec4(color, 1.0);
        }
        """;
    }
}