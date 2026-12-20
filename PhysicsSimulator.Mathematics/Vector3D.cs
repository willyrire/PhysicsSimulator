namespace PhysicsSimulator.Mathematics
{
    public class Vector3D
    {
        public double X { get; }
        public double Y { get; }
        public double Z { get; }

        /**
         * Permet de créer un vecteur en 3D
         * avec les composantes en x, en y et en z
         */
        public Vector3D(
            double x,
            double y,
            double z
        ) {
            X = x;
            Y = y;
            Z = z;
        }

        /**
         * Permet de récupérer le module d'un vecteur
         */
        public double Magnitude()
        {
            // On retourne la norme du vecteur
            return Math.Sqrt(X * X + Y * Y + Z * Z);
        }

        /**
         * Permet l'addition de deux vecteurs
         */
        public static Vector3D operator +(Vector3D a, Vector3D b)
        {
            return new Vector3D(
                a.X + b.X,
                a.Y + b.Y,
                a.Z + b.Z
            );
        }

        /**
         * Permet la soustraction de deux vecteurs
         */
        public static Vector3D operator -(Vector3D a, Vector3D b)
        {
            return new Vector3D(
                a.X - b.X,
                a.Y - b.Y,
                a.Z - b.Z
            );
        }

        /**
         * Permet la multiplication d'un vecteur avec un scalaire
         */
        public static Vector3D operator *(Vector3D a, double scalar)
        {
            return new Vector3D(
                a.X * scalar,
                a.Y * scalar,
                a.Z * scalar
            );
        }

        /**
         * Permet la multiplication d'un vecteur avec un scalaire
         */
        public static Vector3D operator *(double scalar, Vector3D a)
        {
            return a * scalar;
        }

        /**
         * Opération de division d'un vecteur par un scalaire
         */
        public static Vector3D operator /(Vector3D a, double scalar)
        {
            if (scalar == 0)
            {
                throw new DivideByZeroException();
            }

            return new Vector3D(
                a.X / scalar,
                a.Y / scalar,
                a.Z / scalar
            );
        }

        public override string ToString()
        {
            return
               $"""
                Composantes du vecteur : 
                X: {X},
                Y: {Y},
                Z: {Z},

                Module: {Magnitude()}
               """;
        }

        /**
         * Calcul du produit scalaire de deux vecteurs
         */
        public static double Dot(Vector3D a, Vector3D b)
        {
            return (a.X * b.X + a.Y * b.Y + a.Z * b.Z);
        }

        /**
         * Calcul du produit vectoriel de deux vecteurs
         */
        public static Vector3D Cross(Vector3D a, Vector3D b)
        {
            return new Vector3D(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X
            );
        }

        /**
         * Normalisation du vecteur
         */
        public Vector3D Normalize()
        {
            return this / Magnitude();
        }

        /**
         * Récupération de l'angle en degré entre deux angles
         */
        public static double Angle(Vector3D a, Vector3D b)
        {
            return Math.Acos(Vector3D.Dot(a, b)/(a.Magnitude() * b.Magnitude()));
        }
    }
}
