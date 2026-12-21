using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Scalars.Electrics;

using PhysicsSimulator.Engine.Exceptions;
using PhysicsSimulator.Engine.Collisions;
using PhysicsSimulator.Engine.Collisions.Colliders;

namespace PhysicsSimulator.Engine.Bodies
{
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
    }
}