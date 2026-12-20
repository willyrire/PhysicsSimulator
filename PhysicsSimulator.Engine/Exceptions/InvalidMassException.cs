namespace PhysicsSimulator.Engine.Exceptions
{
    public class InvalidMassException : ArgumentOutOfRangeException
    {
        public InvalidMassException(double mass)
        : base(
              nameof(mass),
              mass,
              "La masse doit être un entier positif fini."
        )
        { }
    }
}
