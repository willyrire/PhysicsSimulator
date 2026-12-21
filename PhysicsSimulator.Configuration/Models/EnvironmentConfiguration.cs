namespace PhysicsSimulator.Configuration.Models;

public sealed class EnvironmentConfiguration
{
    public GravityConfiguration Gravity { get; init; } = new();

    public List<PlaneConfiguration> Planes { get; init; } = new();
    public NuclearForceConfiguration NuclearForce { get; set; } = new();
    public ElectrostaticsConfiguration Electrostatics { get; set; } = new();
    public ElectromagnetismConfiguration Electromagnetism { get; set; } = new();
    public UniversalGravityConfiguration UniversalGravity
    {
        get;
        init;
    } = new();
}