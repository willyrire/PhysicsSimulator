using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public double Magnitude()
        {
            // On retourne la norme du vecteur
            return Math.Sqrt(X * X + Y * Y + Z * Z);
        }

        public static Vector3D operator +(Vector3D a, Vector3D b)
        {
            return new Vector3D(
                a.X + b.X,
                a.Y + b.Y,
                a.Z + b.Z
            );
        }

        public static Vector3D operator -(Vector3D a, Vector3D b)
        {
            return new Vector3D(
                a.X - b.X,
                a.Y - b.Y,
                a.Z - b.Z
            );
        }

        public static Vector3D operator *(Vector3D a, double scalar)
        {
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
    }
}
