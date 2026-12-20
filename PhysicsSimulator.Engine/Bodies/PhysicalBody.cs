using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Engine.Exceptions;

namespace PhysicsSimulator.Engine.Bodies
{
    public class PhysicalBody
    {
        public double Mass { get; } // en kg
        public Vector3D Position { get; private set; } // en m
        public Vector3D Velocity { get; private set; } // en m/s
        public Vector3D NetForce { get; private set; } // en N
        public Vector3D Acceleration => NetForce / Mass;

        /**
         * Créer l'objet physique
         */
        public PhysicalBody(double mass, Vector3D position, Vector3D velocity, Vector3D netforce)
        {
            if (mass <= 0 || !double.IsFinite(mass))
            {
                throw new InvalidMassException(mass);
            }
            Mass = mass;
            Position = position;
            Velocity = velocity;
            NetForce = netforce;
        }

        /**
         * Appliquer une force sur l'objet
         */
        public void ApplyForce(Vector3D force)
        {
            NetForce += force;
        }

        /**
         * Appliquer plusieurs forces sur un objet.
         */
        public void ApplyForces(IEnumerable<Vector3D> forces)
        {
            foreach(Vector3D v in forces)
            {
                ApplyForce(v);
            }
        }

        /**
         * Supprimer toutes les forces sur l'objet
         */
        public void ClearForces()
        {
            NetForce = new Vector3D(0, 0, 0);
        }
    }
}