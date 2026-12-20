namespace PhysicsSimulator.Rendering.Shaders
{
    public static class LightingShaderSource
    {
        public const string Vertex = """
        #version 330 core

        layout (location = 0) in vec3 aPosition;
        layout (location = 1) in vec3 aNormal;

        uniform mat4 model;
        uniform mat4 view;
        uniform mat4 projection;

        out vec3 Normal;

        void main()
        {
            Normal = mat3(
                transpose(inverse(model))
            ) * aNormal;

            gl_Position = projection * view * model
                        * vec4(aPosition, 1.0);
        }
        """;

        public const string Fragment = """
        #version 330 core

        in vec3 Normal;

        out vec4 FragColor;

        uniform vec3 objectColor;

        uniform vec3 lightDirection;
        uniform vec3 lightColor;

        uniform float ambientIntensity;
        uniform float diffuseIntensity;

        void main()
        {
            vec3 normal = normalize(Normal);

            vec3 lightDir = normalize(-lightDirection);

            // Ambient lighting
            vec3 ambient = ambientIntensity * lightColor;

            // Diffuse lighting
            float diff = max(dot(normal, lightDir), 0.0);

            vec3 diffuse =
                diff * diffuseIntensity * lightColor;

            vec3 result =
                (ambient + diffuse) * objectColor;

            FragColor = vec4(result, 1.0);
        }
        """;
    }
}