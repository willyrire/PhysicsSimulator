using PhysicsSimulator.Configuration.Models;
using PhysicsSimulator.Configuration.Exceptions;

namespace PhysicsSimulator.Configuration.Validation
{
    public static class ConfigurationValidator
    {
        public static void Validate(
            SimulationConfiguration configuration
        )
        {
            ArgumentNullException.ThrowIfNull(configuration);

            List<string> errors = new();

            if (string.IsNullOrWhiteSpace(configuration.Name))
            {
                errors.Add("name: Experiment name is required.");
            }

            ValidateSimulation(configuration.Simulation, errors);
            ValidateEnvironment(configuration.Environment, errors);
            ValidateBodies(configuration.Bodies, errors);

            if (errors.Count > 0)
            {
                throw new ConfigurationValidationException(errors);
            }
        }

        private static void ValidateSimulation(
            SimulationParameters? simulation,
            List<string> errors
        )
        {
            if (simulation is null)
            {
                errors.Add("simulation: Cannot be null.");
                return;
            }

            ValidatePositive(
                simulation.TimeStep,
                "simulation.timeStep",
                errors
            );

            ValidatePositive(
                simulation.TimeScale,
                "simulation.timeScale",
                errors
            );

            if (simulation.Integrator != "semiImplicitEuler")
            {
                errors.Add(
                    $"simulation.integrator: Unsupported integrator " +
                    $"'{simulation.Integrator}'."
                );
            }
        }

        private static void ValidateEnvironment(
            EnvironmentConfiguration? environment,
            List<string> errors
        )
        {
            if (environment is null)
            {
                errors.Add("environment: Cannot be null.");
                return;
            }

            if (environment.Gravity is null)
            {
                errors.Add("environment.gravity: Cannot be null.");
                return;
            }

            ValidateVector(
                environment.Gravity.Acceleration,
                "environment.gravity.acceleration",
                errors
            );
        }

        private static void ValidateBodies(
            List<BodyConfiguration>? bodies,
            List<string> errors
        )
        {
            if (bodies is null || bodies.Count == 0)
            {
                errors.Add("bodies: At least one body is required.");
                return;
            }

            HashSet<string> identifiers = new(
                StringComparer.Ordinal
            );

            for (int i = 0; i < bodies.Count; i++)
            {
                BodyConfiguration? body = bodies[i];

                string path = $"bodies[{i}]";

                if (body is null)
                {
                    errors.Add($"{path}: Cannot be null.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(body.Id))
                {
                    errors.Add($"{path}.id: ID is required.");
                }
                else if (!identifiers.Add(body.Id))
                {
                    errors.Add(
                        $"{path}.id: Duplicate ID '{body.Id}'."
                    );
                }

                ValidateBody(body, path, errors);
            }
        }

        private static void ValidateBody(
            BodyConfiguration body,
            string path,
            List<string> errors
        )
        {
            if (string.IsNullOrWhiteSpace(body.Name))
            {
                errors.Add($"{path}.name: Name is required.");
            }

            ValidatePositive(
                body.Mass,
                $"{path}.mass",
                errors
            );

            ValidateVector(
                body.Position,
                $"{path}.position",
                errors
            );

            ValidateVector(
                body.Velocity,
                $"{path}.velocity",
                errors
            );

            ValidateGeometry(
                body.Geometry,
                $"{path}.geometry",
                errors
            );

            ValidateAppearance(
                body.Appearance,
                $"{path}.appearance",
                errors
            );
        }

        private static void ValidateGeometry(
            GeometryConfiguration? geometry,
            string path,
            List<string> errors
        )
        {
            if (geometry is null)
            {
                errors.Add($"{path}: Cannot be null.");
                return;
            }

            switch (geometry.Type)
            {
                case "sphere":
                    ValidatePositive(
                        geometry.Radius,
                        $"{path}.radius",
                        errors
                    );
                    break;

                case "cube":
                    ValidatePositive(
                        geometry.Size,
                        $"{path}.size",
                        errors
                    );
                    break;

                default:
                    errors.Add(
                        $"{path}.type: Unsupported geometry " +
                        $"'{geometry.Type}'."
                    );
                    break;
            }
        }

        private static void ValidateAppearance(
            AppearanceConfiguration? appearance,
            string path,
            List<string> errors
        )
        {
            if (appearance is null)
            {
                errors.Add($"{path}: Cannot be null.");
                return;
            }

            if (!ValidateVector(
                appearance.Color,
                $"{path}.color",
                errors
            ))
            {
                return;
            }

            foreach (double component in appearance.Color)
            {
                if (component < 0 || component > 1)
                {
                    errors.Add(
                        $"{path}.color: Components must be " +
                        "between 0 and 1."
                    );

                    break;
                }
            }
        }

        private static void ValidatePositive(
            double value,
            string path,
            List<string> errors
        )
        {
            if (!double.IsFinite(value) || value <= 0)
            {
                errors.Add(
                    $"{path}: Must be finite and greater than zero."
                );
            }
        }

        private static bool ValidateVector(
            double[]? vector,
            string path,
            List<string> errors
        )
        {
            if (vector is null || vector.Length != 3)
            {
                errors.Add(
                    $"{path}: Must contain exactly 3 components."
                );

                return false;
            }

            foreach (double component in vector)
            {
                if (!double.IsFinite(component))
                {
                    errors.Add(
                        $"{path}: All components must be finite."
                    );

                    return false;
                }
            }

            return true;
        }
    }
}
