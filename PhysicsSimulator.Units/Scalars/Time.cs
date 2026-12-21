namespace PhysicsSimulator.Units.Scalars
{
    public readonly struct Time
    {
        public double Seconds { get; }

        public Time(double seconds)
        {
            if (seconds < 0 || !double.IsFinite(seconds))
            {
                throw new ArgumentOutOfRangeException(nameof(seconds));
            }

            Seconds = seconds;
        }

        public static Time FromSeconds(double seconds)
        {
            return new Time(seconds);
        }

        public static Time FromMilliseconds(double milliseconds)
        {
            return new Time(milliseconds / 1000.0);
        }

        public static Time FromMinutes(double minutes)
        {
            return new Time(minutes * 60.0);
        }

        public static Time FromHours(double hours)
        {
            return new Time(hours * 3600.0);
        }

        public static Time operator /(Time left, double scalar)
        {
            return new Time(left.Seconds / scalar);
        }
    }
}