namespace PhysicsSimulator.Mathematics;

public readonly struct QuaternionD : IEquatable<QuaternionD>
{
    public double W { get; }
    public Vector3D Vector { get; }

    public double X => Vector.X;
    public double Y => Vector.Y;
    public double Z => Vector.Z;

    /// <summary>
    /// Particularité des quaternions
    /// </summary>
    public static QuaternionD Zero => new(
        0, Vector3D.Zero
    );

    public static QuaternionD Identity => new(
        1, Vector3D.Zero
    );

    /// <summary>
    /// Créer un quaternions à partir d'un vecteur
    /// </summary>
    /// <param name="w"></param>
    /// <param name="vector"></param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public QuaternionD(double w, Vector3D vector)
    {
        if (!double.IsFinite(w))
            throw new ArgumentOutOfRangeException(nameof(w));

        W = w;

        Vector = vector;
    }

    /// <summary>
    /// Créer un quaternions à partir de données numérique (fabrique automatiquement le vecteur)
    /// </summary>
    /// <param name="w"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public QuaternionD(double w, double x, double y, double z)
        : this(w, new Vector3D(x, y, z))
    {
    }

    public double Magnitude()
    {
        double scale = MaxAbsComponent();

        if (scale == 0.0) return 0.0;

        QuaternionD scaled = this / scale;

        return scale * Math.Sqrt(scaled.MagnitudeSquared());
    }

    public double MagnitudeSquared()
        => W * W + Vector.MagnitudeSquared();

    public double MaxAbsComponent()
        => Math.Max(
            Math.Abs(W),
            Vector.MaxAbsComponent()
        );

    public static QuaternionD operator +(QuaternionD a, QuaternionD b)
        => new(
            a.W + b.W,
            a.Vector + b.Vector
        );

    public static QuaternionD operator -(QuaternionD a, QuaternionD b)
        => new(
            a.W - b.W,
            a.Vector - b.Vector
        );

    public static QuaternionD operator *(QuaternionD q, double scalar)
        => new(
            q.W * scalar,
            q.Vector * scalar
        );

    public static QuaternionD operator *(double scalar, QuaternionD q)
        => q * scalar;

    public static QuaternionD operator /(QuaternionD q, double scalar)
        => new(
            q.W / scalar,
            q.Vector / scalar
        );

    /// <summary>
    /// Renvoie le conjugé du Quaternion
    /// </summary>
    /// <returns></returns>
    public QuaternionD Conjugate()
        => new(
            W,
            -Vector
        );

    /// <summary>
    /// Renvoie le quaternion normalisé
    /// </summary>
    /// <returns></returns>
    public QuaternionD Normalize()
    {
        double scale = MaxAbsComponent();

        if (scale == 0.0)
            throw new InvalidOperationException(
                "Cannot normalize a zero quaternion."
            );

        QuaternionD scaled = this / scale;

        return scaled / Math.Sqrt(scaled.MagnitudeSquared());
    }

    /// <summary>
    /// Renvoie l'inverse du quaternion
    /// </summary>
    /// <returns></returns>
    public QuaternionD Inverse()
    {
        double scale = MaxAbsComponent();

        if (scale == 0.0)
            throw new InvalidOperationException(
                "Cannot invert a zero quaternion."
            );

        QuaternionD scaled = this / scale;

        return (scaled.Conjugate() / scaled.MagnitudeSquared()) / scale;
    }

    public static QuaternionD operator *(QuaternionD a, QuaternionD b)
    {
        double w = a.W * b.W - Vector3D.Dot(a.Vector, b.Vector);

        Vector3D vector = a.W * b.Vector + b.W * a.Vector + Vector3D.Cross(a.Vector, b.Vector);

        return new QuaternionD(
            w,
            vector
        );
    }

    public static QuaternionD FromAxisAngle(
        Vector3D axis,
        double angleRadians
    )
    {
        Vector3D normal = axis.Normalize();
        double halfAngle = angleRadians / 2.0;

        double w = Math.Cos(halfAngle);
        Vector3D vector = normal * Math.Sin(halfAngle);

        return new QuaternionD(w, vector);
    }

    public Vector3D Rotate(Vector3D vector)
    {
        QuaternionD p = new(0, vector);

        QuaternionD rotated = this * p * Inverse();

        return rotated.Vector;
    }

    public Matrix3D ToMatrix3D()
    {
        Vector3D x = Rotate(Vector3D.UnitX);
        Vector3D y = Rotate(Vector3D.UnitY);
        Vector3D z = Rotate(Vector3D.UnitZ);

        return new Matrix3D(x, y, z).Transpose();
    }

    /// <summary>
    /// Équations de structure IEquitable
    /// </summary>

    public bool Equals(QuaternionD other)
    => W.Equals(other.W) && Vector.Equals(other.Vector);

    public override bool Equals(object? obj)
        => obj is QuaternionD other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(W, Vector);

    public static bool operator ==(QuaternionD a, QuaternionD b)
        => a.Equals(b);

    public static bool operator !=(QuaternionD a, QuaternionD b)
        => !a.Equals(b);
}
