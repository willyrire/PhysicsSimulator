namespace PhysicsSimulator.Units.Scalars
{
    public readonly struct Energy
    {
        public double Joules { get; }

        public Energy(double joules)
        {
            if (!double.IsFinite(joules))
            {
                throw new ArgumentOutOfRangeException(nameof(joules));
            }

            Joules = joules;
        }

        public static Energy FromJoules(double joules)
        {
            return new Energy(joules);
        }
    }
}