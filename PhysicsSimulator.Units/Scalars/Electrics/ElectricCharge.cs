using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Vectors.Electrics;

namespace PhysicsSimulator.Units.Scalars.Electrics
{
    public class ElectricCharge
    {
        public double Coulombs { get; }

        public ElectricCharge (double coulombs) => Coulombs = coulombs;

        public static Energy operator *(ElectricCharge charge, ElectricPotential potential)
        {
            return new Energy(charge.Coulombs * potential.Volts);
        }

        public static Energy operator 
            *(ElectricPotential potential, ElectricCharge charge)
        {
            return charge * potential;
        }

        public static ElectricCharge Zero() => new ElectricCharge(0.0);

        /// <summary>
        /// Permet d'obtenir un champ électrique en divisant la force par la charge
        /// </summary>
        /// <param name="force"></param>
        /// <param name="charge"></param>
        /// <returns></returns>
        public static ElectricField operator /(Force force, ElectricCharge charge)
        {
            return new ElectricField(force.Newtons / charge.Coulombs);
        }

        /// <summary>
        /// Obtenir un potentiel électrique en volts provenant de l'énergie divisé par la charge
        /// </summary>
        /// <param name="energy"></param>
        /// <param name="charge"></param>
        /// <returns></returns>
        public static ElectricPotential operator /(Energy energy, ElectricCharge charge)
        {
            return new ElectricPotential(energy.Joules / charge.Coulombs);
        }

        public static ElectricCharge operator -(ElectricCharge charge)
        {
            return new ElectricCharge(-charge.Coulombs);
        }
    }
}