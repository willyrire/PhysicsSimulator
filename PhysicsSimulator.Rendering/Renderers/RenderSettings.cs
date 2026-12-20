using OpenTK.Mathematics;

namespace PhysicsSimulator.Rendering.Renderers
{
    public sealed class RenderSettings
    {
        public bool ShowGrid { get; set; } = true;

        public bool ShowAxes { get; set; } = true;

        public bool Wireframe { get; set; } = false;

        public Vector3 BackgroundColor { get; set; }
            = new Vector3(0.05f, 0.07f, 0.10f);

        public Vector3 GridColor { get; set; }
            = new Vector3(0.25f, 0.25f, 0.30f);
    }
}