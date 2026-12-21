using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Scalars.Electrics;

namespace PhysicsSimulator.Units.Constants;

public static class PhysicalConstants
{
    public const double GravitationalConstant = 6.67430e-11; // m³ • kg^-1 s^-2
    public const double CoulombConstant = 8.9875517923e9; // N•m²/C²
    public static readonly ElectricCharge ElementaryCharge = new(1.602176634e-19); // C
    public const double VacuumPermittivity = 8.8541878188e-12; // F•m^-1
    public static readonly Mass ProtonMass = Mass.FromKilograms(1.67262192595e-27); // kg
    public static readonly Mass NeutronMass = Mass.FromKilograms(1.67492750056e-27); // kg
    public static readonly Mass ElectronMass = Mass.FromKilograms(9.1093837139e-31); // Kg
}