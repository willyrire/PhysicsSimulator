namespace PhysicsSimulator.Mathematics
{
    public readonly struct Matrix3D : IEquatable<Matrix3D>
    {
        public Vector3D Row1 { get; }
        public Vector3D Row2 { get; }
        public Vector3D Row3 { get; }

        public static Matrix3D Zero => new(
            Vector3D.Zero,
            Vector3D.Zero,
            Vector3D.Zero
        );
        public static Matrix3D Identity => new(
            Vector3D.UnitX,
            Vector3D.UnitY,
            Vector3D.UnitZ
        );

        /// <summary>
        /// Une matrice 3D est constitué de 3 rangées qui sont des vecteurs
        /// </summary>
        /// <param name="row1"></param>
        /// <param name="row2"></param>
        /// <param name="row3"></param>
        public Matrix3D(
            Vector3D row1,
            Vector3D row2,
            Vector3D row3
        )
        {
            Row1 = row1;
            Row2 = row2;
            Row3 = row3;
        }

        public static Matrix3D Diagonal(double x, double y, double z)
        {
            return new Matrix3D(
                new Vector3D(x, 0, 0),
                new Vector3D(0, y, 0),
                new Vector3D(0, 0, z)
            );
        }

        public static Matrix3D operator +(Matrix3D a, Matrix3D b)
        {
            return new Matrix3D(
                a.Row1 + b.Row1,
                a.Row2 + b.Row2,
                a.Row3 + b.Row3
            );
        }

        public static Vector3D operator *(
            Matrix3D matrix,
            Vector3D vector
        ) => new(
            Vector3D.Dot(matrix.Row1, vector),
            Vector3D.Dot(matrix.Row2, vector),
            Vector3D.Dot(matrix.Row3, vector)
        );

        public Vector3D Column1 => new(
            Row1.X, Row2.X, Row3.X
        );
        public Vector3D Column2 => new(
            Row1.Y, Row2.Y, Row3.Y
        );
        public Vector3D Column3 => new(
            Row1.Z, Row2.Z, Row3.Z
        );

        public Matrix3D Transpose() => new(
            Column1,
            Column2,
            Column3
        );

        /// <summary>
        /// Soustraction de deux matrices
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static Matrix3D operator -(Matrix3D a, Matrix3D b)
            => new(
               a.Row1 - b.Row1,
               a.Row2 - b.Row2,
               a.Row3 - b.Row3
            );
        /// <summary>
        /// Multiplication d'une matrice par un scalaire
        /// </summary>
        /// <param name="a"></param>
        /// <param name="scalar"></param>
        /// <returns></returns>
        public static Matrix3D operator *(Matrix3D a, double scalar)
            => new(
                a.Row1 * scalar,
                a.Row2 * scalar,
                a.Row3 * scalar
            );
        public static Matrix3D operator *(double scalar, Matrix3D a)
            => a * scalar;

        public static Matrix3D operator /(Matrix3D a, double scalar)
            => new(
                a.Row1 / scalar,
                a.Row2 / scalar,
                a.Row3 / scalar
            );

        public static Matrix3D operator *(Matrix3D a, Matrix3D b)
        {
            Matrix3D bt = b.Transpose();

            return new(
                bt * a.Row1,
                bt * a.Row2,
                bt * a.Row3
            );
        }

        public double Determinant() =>
            Vector3D.Dot(Row1, Vector3D.Cross(Row2, Row3));

        public Matrix3D CofactorMatrix() => new(
            Vector3D.Cross(Row2, Row3),
            Vector3D.Cross(Row3, Row1),
            Vector3D.Cross(Row1, Row2)
        );

        public Matrix3D Adjugate() =>
            CofactorMatrix().Transpose();

        public Matrix3D Inverse()
        {
            double scale = MaxAbsComponent();

            if (scale == 0.0)
                throw new InvalidOperationException(
                    "The matrix is singular."
                );

            Matrix3D normalized = this / scale;

            double determinant = normalized.Determinant();

            if (determinant == 0.0)
                throw new InvalidOperationException(
                    "The matrix is singular."
                );

            return (normalized.Adjugate() / determinant) / scale;
        }

        public double MaxAbsComponent()
        {
            return Math.Max(
                Row1.MaxAbsComponent(),
                Math.Max(
                    Row2.MaxAbsComponent(), 
                    Row3.MaxAbsComponent()
                )
            );
        }

        public bool Equals(Matrix3D other) =>
            Row1.Equals(other.Row1) &&
            Row2.Equals(other.Row2) &&
            Row3.Equals(other.Row3);

        public override bool Equals(object? obj) =>
            obj is Matrix3D other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(Row1, Row2, Row3);

        public static bool operator ==(Matrix3D a, Matrix3D b) =>
            a.Equals(b);

        public static bool operator !=(Matrix3D a, Matrix3D b) =>
            !a.Equals(b);
    }
}