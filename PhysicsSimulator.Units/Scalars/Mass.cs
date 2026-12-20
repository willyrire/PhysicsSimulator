namespace PhysicsSimulator.Units.Scalars
{
    public readonly struct Mass
    {
        public double Kilograms { get; }

        public Mass(double kilograms)
        {
            if (kilograms < 0 || !double.IsFinite(kilograms))
            {
                throw new ArgumentOutOfRangeException(nameof(kilograms));
            }

            Kilograms = kilograms;
        }

        public static Mass FromKilograms(double kilograms)
        {
            return new Mass(kilograms);
        }

        public static Mass FromGrams(double grams)
        {
            return new Mass(grams / 1000.0);
        }

        public static Mass FromMilligrams(double milligrams)
        {
            return new Mass(milligrams / 1_000_000.0);
        }

        public static Mass FromTonnes(double tonnes)
        {
            return new Mass(tonnes * 1000.0);
        }

        public static Mass FromPounds(double pounds)
        {
            return new Mass(pounds * 0.45359237);
        }
    }
}