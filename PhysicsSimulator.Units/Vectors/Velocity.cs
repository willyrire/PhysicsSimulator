using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors.Electrics;

namespace PhysicsSimulator.Units.Vectors
{
    public readonly struct Velocity
    {
        public Vector3D MetersPerSecond { get; }

        public Velocity(Vector3D metersPerSecond)
        {
            MetersPerSecond = metersPerSecond;
        }

        public Velocity(double x, double y, double z)
            : this(new Vector3D(x, y, z))
        {
        }

        public static Velocity Zero => new Velocity(0, 0, 0);

        public static Momentum operator *(Mass mass, Velocity velocity)
        {
            return new Momentum(
                mass.Kilograms * velocity.MetersPerSecond
            );
        }

        /// <summary>
        /// Calcule l'énergie cinétique associée à une masse
        /// se déplaçant à cette vitesse.
        /// </summary>
        public Energy GetKineticEnergy(Mass mass)
        {
            return Energy.FromJoules(
                0.5 * mass.Kilograms * MetersPerSecond.MagnitudeSquared()
            );
        }

        /// <summary>
        /// Additionne deux vecteurs de vitesse.
        /// </summary>
        public static Velocity operator +(Velocity a, Velocity b)
        {
            return new Velocity(
                a.MetersPerSecond + b.MetersPerSecond
            );
        }

        public static Displacement operator *(Velocity velocity, Time time)
        {
            return new Displacement(
                velocity.MetersPerSecond * time.Seconds
            );
        }

        public static Displacement operator *(Time time, Velocity velocity)
        {
            return velocity * time;
        }

        public static ElectricField operator *(Velocity velocity, MagneticField magneticField)
        {
            return new ElectricField(
                Vector3D.Cross(
                    velocity.MetersPerSecond,
                    magneticField.Teslas
                )
            );
        }

        public static Velocity Cross(
            Velocity velocity,
            Vector3D dimensionless)
        {
            return new Velocity(
                Vector3D.Cross(velocity.MetersPerSecond, dimensionless)
            );
        }
    }
}