using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Scalars.Electrics;

namespace PhysicsSimulator.Units.Vectors.Electrics
{
    public class ElectricField
    {
        public Vector3D NewtonsPerCoulomb { get; }

        public ElectricField (Vector3D newtonsPerCoulomb)
        {
            NewtonsPerCoulomb = newtonsPerCoulomb;
        }

        /// <summary>
        /// Obtenir une force en newton en multipliant des newtons/coulombs * coulombs
        /// </summary>
        /// <param name="field"></param>
        /// <param name="charge"></param>
        /// <returns></returns>
        public static Force operator *(ElectricField field, ElectricCharge charge)
        {
            return new Force(field.NewtonsPerCoulomb * charge.Coulombs);
        }

        /// <summary>
        /// Obtenir une force en newton en multipliant des newtons/coulombs * coulombs
        /// </summary>
        /// <param name="charge"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public static Force operator *(ElectricCharge charge, ElectricField field)
        {
            return field * charge;
        }

        public static ElectricField FromPotentialDifference(ElectricPotential potentialDifference, Distance distance, Vector3D direction)
        {
            if (distance.Meters <= 0) 
                throw new ArgumentOutOfRangeException(nameof(distance));

            Vector3D unitDirection = direction.Normalize();

            double component = -potentialDifference.Volts / distance.Meters;

            return new ElectricField(unitDirection * component);
        }

        public static ElectricField operator +(ElectricField fieldA, ElectricField fieldB)
        {
            return new ElectricField(fieldA.NewtonsPerCoulomb + fieldB.NewtonsPerCoulomb);
        }

        public static ElectricField Zero => new(Vector3D.Zero);
    }
}
