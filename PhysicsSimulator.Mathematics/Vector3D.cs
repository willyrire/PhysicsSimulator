namespace PhysicsSimulator.Mathematics
{
    /// <summary>
    /// Représente un vecteur mathématique immuable en trois dimensions.
    /// </summary>
    public readonly struct Vector3D : IEquatable<Vector3D>
    {
        public double X { get; }
        public double Y { get; }
        public double Z { get; }

        public static Vector3D Zero => new(0, 0, 0);

        public static Vector3D UnitX => new(1, 0, 0);
        public static Vector3D UnitY => new(0, 1, 0);
        public static Vector3D UnitZ => new(0, 0, 1);

        public bool IsZero => X == 0 && Y == 0 && Z == 0;

        /// <summary>
        /// Permet de créer un vecteur en trois dimensions.
        /// </summary>
        public Vector3D(double x, double y, double z)
        {
            ValidateFinite(x, nameof(x));
            ValidateFinite(y, nameof(y));
            ValidateFinite(z, nameof(z));

            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>
        /// Retourne le carré de la norme du vecteur.
        /// </summary>
        public double MagnitudeSquared()
        {
            return X * X + Y * Y + Z * Z;
        }

        /// <summary>
        /// Retourne la norme du vecteur.
        /// </summary>
        public double Magnitude()
        {
            double scale = Math.Max(
                Math.Abs(X),
                Math.Max(Math.Abs(Y), Math.Abs(Z))
            );

            if (scale == 0)
            {
                return 0;
            }

            double x = X / scale;
            double y = Y / scale;
            double z = Z / scale;

            return scale * Math.Sqrt(x * x + y * y + z * z);
        }

        /// <summary>
        /// Permet l'addition de deux vecteurs.
        /// </summary>
        public static Vector3D operator +(Vector3D a, Vector3D b)
        {
            return new Vector3D(
                a.X + b.X,
                a.Y + b.Y,
                a.Z + b.Z
            );
        }

        /// <summary>
        /// Permet la soustraction de deux vecteurs.
        /// </summary>
        public static Vector3D operator -(Vector3D a, Vector3D b)
        {
            return new Vector3D(
                a.X - b.X,
                a.Y - b.Y,
                a.Z - b.Z
            );
        }

        /// <summary>
        /// Retourne le vecteur opposé.
        /// </summary>
        public static Vector3D operator -(Vector3D vector)
        {
            return new Vector3D(
                -vector.X,
                -vector.Y,
                -vector.Z
            );
        }

        /// <summary>
        /// Permet la multiplication d'un vecteur par un scalaire.
        /// </summary>
        public static Vector3D operator *(Vector3D a, double scalar)
        {
            ValidateFinite(scalar, nameof(scalar));

            return new Vector3D(
                a.X * scalar,
                a.Y * scalar,
                a.Z * scalar
            );
        }

        public static Vector3D operator *(double scalar, Vector3D a)
        {
            return a * scalar;
        }

        /// <summary>
        /// Permet la division d'un vecteur par un scalaire.
        /// </summary>
        public static Vector3D operator /(Vector3D a, double scalar)
        {
            ValidateFinite(scalar, nameof(scalar));

            if (scalar == 0)
            {
                throw new DivideByZeroException(
                    "Cannot divide a vector by zero."
                );
            }

            return new Vector3D(
                a.X / scalar,
                a.Y / scalar,
                a.Z / scalar
            );
        }

        /// <summary>
        /// Calcule le produit scalaire de deux vecteurs.
        /// </summary>
        public static double Dot(Vector3D a, Vector3D b)
        {
            return a.X * b.X
                 + a.Y * b.Y
                 + a.Z * b.Z;
        }

        public static double operator *(Vector3D a, Vector3D b)
        {
            return Dot(a, b);
        }

        /// <summary>
        /// Calcule le produit vectoriel de deux vecteurs.
        /// </summary>
        public static Vector3D Cross(Vector3D a, Vector3D b)
        {
            return new Vector3D(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X
            );
        }

        /// <summary>
        /// Retourne un vecteur unitaire de même direction.
        /// </summary>
        public Vector3D Normalize()
        {
            if (IsZero)
            {
                throw new InvalidOperationException(
                    "Cannot normalize a zero vector."
                );
            }

            double scale = Math.Max(
                Math.Abs(X),
                Math.Max(Math.Abs(Y), Math.Abs(Z))
            );

            Vector3D scaled = this / scale;

            return scaled / scaled.Magnitude();
        }

        /// <summary>
        /// Calcule l'angle en radians entre deux vecteurs.
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>angle en radians</returns>
        public static double Angle(Vector3D a, Vector3D b)
        {
            Vector3D normalizedA = a.Normalize();
            Vector3D normalizedB = b.Normalize();

            double cosine = Dot(normalizedA, normalizedB);

            return Math.Acos(Math.Clamp(cosine, -1.0, 1.0));
        }

        /// <summary>
        /// Calcule l'angle en degrés entre deux vecteurs.
        /// </summary>
        public static double AngleDegrees(Vector3D a, Vector3D b)
        {
            return Angle(a, b) * 180.0 / Math.PI;
        }

        /// <summary>
        /// Calcule la distance euclidienne entre deux points.
        /// </summary>
        public static double Distance(Vector3D a, Vector3D b)
        {
            return (b - a).Magnitude();
        }

        /// <summary>
        /// Calcule le carré de la distance euclidienne.
        /// </summary>
        public static double DistanceSquared(Vector3D a, Vector3D b)
        {
            return (b - a).MagnitudeSquared();
        }

        /// <summary>
        /// Calcule la projection du vecteur sur un autre vecteur.
        /// </summary>
        public Vector3D ProjectOnto(Vector3D target)
        {
            Vector3D direction = target.Normalize();

            return direction * Dot(this, direction);
        }

        /// <summary>
        /// Effectue une interpolation linéaire entre deux vecteurs.
        /// </summary>
        public static Vector3D Lerp(Vector3D a, Vector3D b, double t)
        {
            ValidateFinite(t, nameof(t));

            if (t < 0 || t > 1)
            {
                throw new ArgumentOutOfRangeException(nameof(t));
            }

            return a * (1.0 - t) + b * t;
        }

        /// <summary>
        /// Vérifie l'égalité exacte de deux vecteurs.
        /// </summary>
        public bool Equals(Vector3D other)
        {
            return X == other.X
                && Y == other.Y
                && Z == other.Z;
        }

        public override bool Equals(object? obj)
        {
            return obj is Vector3D other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }

        public static bool operator ==(Vector3D a, Vector3D b)
        {
            return a.Equals(b);
        }

        public static bool operator !=(Vector3D a, Vector3D b)
        {
            return !a.Equals(b);
        }

        /// <summary>
        /// Vérifie l'égalité approximative de deux vecteurs
        /// selon une tolérance absolue.
        /// </summary>
        public bool ApproximatelyEquals(
            Vector3D other,
            double tolerance = 1e-9
        )
        {
            ValidateFinite(tolerance, nameof(tolerance));

            if (tolerance < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(tolerance)
                );
            }

            return Math.Abs(X - other.X) <= tolerance
                && Math.Abs(Y - other.Y) <= tolerance
                && Math.Abs(Z - other.Z) <= tolerance;
        }

        /// <summary>
        /// Vérifie qu'une valeur numérique est finie.
        /// </summary>
        private static void ValidateFinite(
            double value,
            string parameterName
        )
        {
            if (!double.IsFinite(value))
            {
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    value,
                    "Value must be finite."
                );
            }
        }

        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }

        public double MaxAbsComponent()
        {
            return Math.Max(
                Math.Abs(X),
                Math.Max(Math.Abs(Y), Math.Abs(Z))
            );
        }
    }
}