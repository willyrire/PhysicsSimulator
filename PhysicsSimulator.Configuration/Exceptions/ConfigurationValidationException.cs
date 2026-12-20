namespace PhysicsSimulator.Configuration.Exceptions
{
    public sealed class ConfigurationValidationException : Exception
    {
        public IReadOnlyList<string> Errors { get; }

        public ConfigurationValidationException(
            IEnumerable<string> errors
        ) : this(errors.ToArray())
        {
        }

        private ConfigurationValidationException(string[] errors)
            : base(string.Join(Environment.NewLine, errors))
        {
            Errors = Array.AsReadOnly(errors);
        }
    }
}