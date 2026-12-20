using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;

namespace PhysicsSimulator.Units.Vectors
{
    public readonly struct Acceleration
    {
        public Vector3D MetersPerSecondSquared { get; }

        public Acceleration(Vector3D metersPerSecondSquared)
        {
            MetersPerSecondSquared = metersPerSecondSquared;
        }

        public Acceleration(double x, double y, double z)
            : this(new Vector3D(x, y, z))
        {
        }

        public static Acceleration Zero => new Acceleration(0, 0, 0);

        public static Force operator *(Mass mass, Acceleration acceleration)
        {
            return new Force(acceleration.MetersPerSecondSquared * mass.Kilograms);
        }

        public static Force operator *(Acceleration acceleration, Mass mass)
        {
            return mass * acceleration;
        }

        public static Velocity operator *(Acceleration acceleration, Time time)
        {
            return new Velocity(acceleration.MetersPerSecondSquared * time.Seconds);
        }

        public static Velocity operator *(Time time, Acceleration acceleration)
        {
            return acceleration * time;
        }
    }
}