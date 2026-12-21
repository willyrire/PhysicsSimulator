namespace PhysicsSimulator.Units.Scalars
{
    public readonly struct Distance
    {
        public double Meters { get; }

        public Distance(double meters)
        {
            if (meters < 0 || !double.IsFinite(meters))
            {
                throw new ArgumentOutOfRangeException(nameof(meters));
            }

            Meters = meters;
        }

        public static Distance FromMeters(double meters)
        {
            return new Distance(meters);
        }

        public static bool operator ==(Distance left, double right)
        {
            return left.Meters.Equals(right);
        }

        public static bool operator !=(Distance left, double right) 
        { 
            return !left.Meters.Equals(right); 
        }
    }
}