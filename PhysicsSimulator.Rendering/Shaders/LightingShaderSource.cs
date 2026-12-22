namespace PhysicsSimulator.Rendering.Shaders
{
    public static class LightingShaderSource
    {
        public const string Vertex = """
            #version 330 core

            layout(location = 0) in vec3 aPosition;
            layout(location = 1) in vec3 aNormal;
            layout(location = 2) in vec2 aTexCoord;

            uniform mat4 model;
            uniform mat4 view;
            uniform mat4 projection;

            out vec3 Normal;
            out vec2 TexCoord;

            void main()
            {
                gl_Position =
                    projection *
                    view *
                    model *
                    vec4(aPosition, 1.0);

                Normal =
                    mat3(transpose(inverse(model))) *
                    aNormal;

                TexCoord = aTexCoord;
            }
            """;

        public const string Fragment = """
            #version 330 core

            in vec3 Normal;
            in vec2 TexCoord;

            uniform vec3 objectColor;

            uniform vec3 lightDirection;
            uniform vec3 lightColor;

            uniform float ambientIntensity;
            uniform float diffuseIntensity;

            uniform sampler2D diffuseTexture;
            uniform int hasTexture;

            out vec4 FragColor;

            void main()
            {
                vec3 normal = normalize(Normal);

                vec3 direction =
                    normalize(-lightDirection);

                float diffuse = max(
                    dot(normal, direction),
                    0.0
                );

                vec3 lighting = lightColor * (
                    ambientIntensity +
                    diffuseIntensity * diffuse
                );

                vec3 baseColor = objectColor;

                if (hasTexture == 1)
                {
                    baseColor *= texture(
                        diffuseTexture,
                        TexCoord
                    ).rgb;
                }

                FragColor = vec4(
                    baseColor * lighting,
                    1.0
                );
            }
            """;
    }
}