using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors.Electrics;

namespace PhysicsSimulator.Units.Vectors
{
    public readonly struct Force
    {
        public Vector3D Newtons { get; }

        public double Magnitude => Newtons.Magnitude();

        public Force(Vector3D newtons)
        {
            Newtons = newtons;
        }

        public Force(double x, double y, double z)
            : this(new Vector3D(x, y, z))
        {
        }

        public static Force Zero => new(Vector3D.Zero);

        /// <summary>
        /// Additionne deux forces.
        /// </summary>
        public static Force operator +(Force a, Force b)
        {
            return new Force(a.Newtons + b.Newtons);
        }

        /// <summary>
        /// Soustrait deux forces.
        /// </summary>
        public static Force operator -(Force a, Force b)
        {
            return new Force(a.Newtons - b.Newtons);
        }

        /// <summary>
        /// Retourne la force opposée.
        /// </summary>
        public static Force operator -(Force force)
        {
            return new Force(-force.Newtons);
        }

        /// <summary>
        /// Multiplie une force par un scalaire.
        /// </summary>
        public static Force operator *(Force force, double scalar)
        {
            return new Force(force.Newtons * scalar);
        }

        public static Force operator *(double scalar, Force force)
        {
            return force * scalar;
        }

        /// <summary>
        /// Divise une force par un scalaire.
        /// </summary>
        public static Force operator /(Force force, double scalar)
        {
            return new Force(force.Newtons / scalar);
        }

        /// <summary>
        /// Calcule l'accélération résultante d'une force
        /// appliquée à une masse.
        /// </summary>
        public static Acceleration operator /(Force force, Mass mass)
        {
            if (mass.Kilograms <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(mass),
                    "Mass must be strictly positive."
                );
            }

            return new Acceleration(
                force.Newtons / mass.Kilograms
            );
        }

        /// <summary>
        /// Calcule l'impulsion d'une force constante
        /// appliquée pendant une durée.
        /// </summary>
        public static Impulse operator *(Force force, Time time)
        {
            return new Impulse(force.Newtons * time.Seconds);
        }

        /// <summary>
        /// Calcule le travail effectué par une force constante.
        /// </summary>
        public static Energy Dot(Force force, Displacement displacement)
        {
            return Energy.FromJoules(
                Vector3D.Dot(force.Newtons, displacement.Meters)
            );
        }

        public override string ToString()
        {
            return $"{Newtons} N";
        }
    }
}