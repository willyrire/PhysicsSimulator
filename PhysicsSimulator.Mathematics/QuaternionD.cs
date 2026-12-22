namespace PhysicsSimulator.Mathematics;

public readonly struct QuaternionD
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
        => Math.Sqrt(MagnitudeSquared());

    public double MagnitudeSquared()
        => W * W + Vector.MagnitudeSquared();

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
        => this / Magnitude();

    /// <summary>
    /// Renvoie l'inverse du quaternion
    /// </summary>
    /// <returns></returns>
    public QuaternionD Inverse()
        => Conjugate() / MagnitudeSquared();
}
