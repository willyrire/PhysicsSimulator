using PhysicsSimulator.Mathematics;

using PhysicsSimulator.Engine.Collisions;
using PhysicsSimulator.Engine.Exceptions;
using PhysicsSimulator.Engine.Collisions.Colliders;

using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Tensors;
using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Scalars.Physics;
using PhysicsSimulator.Units.Scalars.Electrics;
using PhysicsSimulator.Units.Vectors.Rotations;

namespace PhysicsSimulator.Engine.Bodies;

public class PhysicalBody
{
    public ParticleType ParticleType { get; private set; } = ParticleType.Custom;
    public bool IsNucleon =>
        ParticleType is ParticleType.Proton or ParticleType.Neutron;
    public ICollider? Collider { get; private set; }

    public ElectricCharge Charge { get; private set; }

    public PhysicsMaterial Material { get; private set; } = new PhysicsMaterial();

    public Mass Mass { get; }

    public Position Position { get; private set; }

    public Velocity Velocity { get; private set; }

    public Force NonMagneticForce { get; private set; } = Force.Zero;

    public Force MagneticForce { get; private set; } = Force.Zero;

    public Force NetForce => NonMagneticForce + MagneticForce;

    public Acceleration Acceleration => NetForce / Mass;

    public Acceleration NonMagneticAcceleration =>
        NonMagneticForce / Mass;

    public Momentum Momentum => Mass * Velocity;

    public Energy KineticEnergy => Velocity.GetKineticEnergy(Mass);

    /*
     * Propriétés physiques de rotation
     */

    public QuaternionD Orientation { get; private set; }
        = QuaternionD.Identity;

    public AngularVelocity AngularVelocity { get; private set; }
        = AngularVelocity.Zero;

    public Torque NetTorque { get; private set; }
        = Torque.Zero;

    public InertiaTensor LocalInertiaTensor { get; private set; }
        = InertiaTensor.Zero;

    public InverseInertiaTensor LocalInverseInertiaTensor { get; private set; }
        = InverseInertiaTensor.Zero;

    public InertiaTensor WorldInertiaTensor
        => LocalInertiaTensor.Rotate(Orientation);

    public InverseInertiaTensor WorldInverseInertiaTensor
        => LocalInverseInertiaTensor.Rotate(Orientation);

    public AngularMomentum AngularMomentum
        => WorldInertiaTensor * AngularVelocity;

    public bool CanRotate
        => !LocalInverseInertiaTensor
            .InverseKilogramMetersSquared
            .Equals(Matrix3D.Zero);

    public InverseMass InverseMass
        => InverseMass.FromMass(Mass);

    /// <summary>
    /// Crée un objet physique.
    /// </summary>
    public PhysicalBody(
        Mass mass,
        Position position,
        Velocity velocity
    )
    {
        if (mass.Kilograms <= 0 || !double.IsFinite(mass.Kilograms))
        {
            throw new InvalidMassException(mass.Kilograms);
        }

        Mass = mass;
        Position = position;
        Velocity = velocity;
    }

    /// <summary>
    /// Applique une force sur l'objet.
    /// </summary>
    public void ApplyForce(Force force)
    {
        NonMagneticForce += force;
    }

    public void ApplyForce(Force force, Position applicationPoint)
    {
        Displacement offset = applicationPoint - Position;

        ApplyForce(force);
        ApplyTorque(Displacement.Cross(offset, force));
    }

    public void ApplyMagneticForce(Force force)
    {
        MagneticForce += force;
    }

    /// <summary>
    /// Applique plusieurs forces sur l'objet.
    /// </summary>
    public void ApplyForces(IEnumerable<Force> forces)
    {
        ArgumentNullException.ThrowIfNull(forces);

        foreach (Force force in forces)
        {
            ApplyForce(force);
        }
    }

    /// <summary>
    /// Supprime toutes les forces accumulées sur l'objet.
    /// </summary>
    public void ClearForces()
    {
        NonMagneticForce = Force.Zero;
        MagneticForce = Force.Zero;

        ClearTorque();
    }

    /// <summary>
    /// Applique une impulsion à l'objet.
    /// </summary>
    public void ApplyImpulse(Impulse impulse)
    {
        Velocity += impulse / Mass;
    }

    /// <summary>
    /// Modifie la position de l'objet.
    /// </summary>
    public void SetPosition(Position position)
    {
        Position = position;
    }

    /// <summary>
    /// Modifie la vitesse de l'objet.
    /// </summary>
    public void SetVelocity(Velocity velocity)
    {
        Velocity = velocity;
    }

    public void SetCollider(ICollider? collider)
    {
        Collider = collider;
    }

    public void SetMaterial(PhysicsMaterial material)
    {
        ArgumentNullException.ThrowIfNull(material);

        Material = material;
    }

    public void SetCharge(ElectricCharge charge)
    {
        Charge = charge;
    }

    public void SetParticleType(ParticleType particleType)
    {
        ParticleType = particleType;
    }

    public void SetInertiaTensor(InertiaTensor tensor)
    {
        InverseInertiaTensor inverse = tensor.Inverse();

        LocalInertiaTensor = tensor;
        LocalInverseInertiaTensor = inverse;
    }

    public void SetOrientation(QuaternionD orientation)
        => Orientation = orientation.Normalize();

    public void SetAngularVelocity(AngularVelocity angularVelocity)
    {
        if (!CanRotate && !angularVelocity.Equals(AngularVelocity.Zero))
            throw new InvalidOperationException(
                "Rotation is disabled for this body."
            );

        AngularVelocity = angularVelocity;
    }

    public void ApplyTorque(Torque torque)
        => NetTorque += torque;

    public void ClearTorque()
        => NetTorque = Torque.Zero;

    public void ApplyAngularImpulse(AngularImpulse impulse)
    {
        if (!CanRotate)
            return;

        AngularVelocity += WorldInverseInertiaTensor * impulse;
    }

    public void ApplyImpulse(Impulse impulse, Position applicationPoint)
    {
        Displacement offset = applicationPoint - Position;

        ApplyImpulse(impulse);
        ApplyAngularImpulse(Displacement.Cross(offset, impulse));
    }

    public AngularAcceleration AngularAcceleration
    {
        get
        {
            if (!CanRotate)
                return AngularAcceleration.Zero;

            Torque gyroscopicTorque = AngularVelocity.Cross(
                AngularVelocity,
                AngularMomentum
            );

            return WorldInverseInertiaTensor *
                (NetTorque - gyroscopicTorque);
        }
    }

    /// <summary>
    /// Permet de simuler les collisions avec frictions à un point donné.
    /// </summary>
    /// <param name="point"></param>
    /// <returns></returns>
    public Velocity GetVelocityAtPoint(Position point)
    {
        Displacement offset = point - Position;

        return Velocity + AngularVelocity.Cross(
            AngularVelocity,
            offset
        );
    }

    public InverseMass GetEffectiveInverseMass(
        Position point,
        Vector3D direction
        )
    {
        if (!CanRotate)
            return InverseMass;

        Displacement offset = point - Position;

        return InverseMass +
            WorldInverseInertiaTensor.GetEffectiveInverseMass(
                offset,
                direction
            );
    }
}