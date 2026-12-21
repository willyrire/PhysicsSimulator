using PhysicsSimulator.Mathematics;

namespace PhysicsSimulator.Units.Vectors.Electrics
{
    public class MagneticField
    {
        public Vector3D Teslas { get; }

        public MagneticField(Vector3D teslas)
        {
            Teslas = teslas;
        }
    }
}
