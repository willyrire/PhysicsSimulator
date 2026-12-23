using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Tensors;

namespace PhysicsSimulator.Engine.Inertia;

public static class InertiaTensorFactory
{
    public static InertiaTensor SolidSphere(
        Mass mass,
        Distance radius
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
            mass.Kilograms
        );

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
            radius.Meters
        );

        double r = radius.Meters;

        double inertia = (2.0 / 5.0) * mass.Kilograms * r * r;

        ValidateFinitePositive(inertia, "solid.sphere.inertia");

        return new InertiaTensor(
            Matrix3D.Diagonal(inertia, inertia, inertia)
        );
    }

    public static InertiaTensor SolidCube(
        Mass mass,
        Distance sideLength
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mass.Kilograms);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sideLength.Meters);

        double a = sideLength.Meters;

        double inertia = (1.0 / 6.0) * mass.Kilograms * a * a;

        ValidateFinitePositive(inertia, "solid.cube.inertia");

        return new InertiaTensor(
            Matrix3D.Diagonal(inertia, inertia, inertia)
        );
    }

    public static InertiaTensor SolidBox(
        Mass mass,
        Distance width,
        Distance height,
        Distance depth
    )
    {
        // Valider les quatre paramètres
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mass.Kilograms);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width.Meters);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height.Meters);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(depth.Meters);

        double ws = width.Meters * width.Meters;
        double hs = height.Meters * height.Meters;
        double ds = depth.Meters * depth.Meters;
        double m = mass.Kilograms;
        // Calculer Ixx, Iyy et Izz
        double mbc = m / 12;
        double inertiaXX = mbc * (hs + ds);
        double inertiaYY = mbc * (ws + ds);
        double inertiaZZ = mbc * (ws + hs);

        // Valider les trois moments d'inertie
        ValidateFinitePositive(inertiaXX, "solid.box.XX.Inertia");
        ValidateFinitePositive(inertiaYY, "solid.box.YY.Inertia");
        ValidateFinitePositive(inertiaZZ, "solid.box.ZZ.Inertia");

        // Retourner le tenseur diagonal

        return new(
            Matrix3D.Diagonal(
                inertiaXX,
                inertiaYY,
                inertiaZZ
            )
        );
    }

    private static void ValidateFinitePositive(double number, string path)
    {
        if (!double.IsFinite(number) || number <= 0.0)
            throw new InvalidOperationException(
                $"[InertiaTensorFactory] une valeur dans {path} est invalide."
            );
    }
}