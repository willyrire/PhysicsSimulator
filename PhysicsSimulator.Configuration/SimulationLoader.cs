using System.Text.Json;
using System.Text.Json.Serialization;
using PhysicsSimulator.Configuration.Models;
using PhysicsSimulator.Configuration.Validation;

namespace PhysicsSimulator.Configuration
{
    public static class SimulationLoader
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            UnmappedMemberHandling =
                JsonUnmappedMemberHandling.Disallow
        };

        public static SimulationConfiguration Load(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            string json = File.ReadAllText(path);

            return Parse(json);
        }

        public static SimulationConfiguration Parse(string json)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(json);

            SimulationConfiguration configuration =
                JsonSerializer.Deserialize<SimulationConfiguration>(
                    json,
                    Options
                )
                ?? throw new JsonException(
                    "Invalid simulation configuration."
                );

            ConfigurationValidator.Validate(configuration);

            return configuration;
        }
    }
}