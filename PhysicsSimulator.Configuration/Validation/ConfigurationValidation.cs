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
            }
            else
            {
                ValidateVector(
                    environment.Gravity.Acceleration,
                    "environment.gravity.acceleration",
                    errors
                );
            }

            if (environment.UniversalGravity is null)
            {
                errors.Add("environment.universalGravity cannot be null.");
            }

            ValidatePlanes(
                environment.Planes,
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

            ValidateCollider(
                body.Collider,
                $"{path}.collider",
                errors
            );

            ValidateMaterial(
                body.Material,
                $"{path}.material",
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

        private static void ValidateMaterial(
            MaterialConfiguration? material,
            string path,
            List<string> errors
        )
        {
            if (material is null)
            {
                errors.Add($"{path} is required.");
                return;
            }

            if (!double.IsFinite(material.Restitution) ||
                material.Restitution < 0 ||
                material.Restitution > 1)
            {
                errors.Add(
                    $"{path}.restitution must be between 0 and 1."
                );
            }

            if (!double.IsFinite(material.Friction) ||
                material.Friction < 0)
            {
                errors.Add(
                    $"{path}.friction must be finite and non-negative."
                );
            }
        }

        private static void ValidateCollider(
            ColliderConfiguration? collider,
            string path,
            List<string> errors
        )
        {
            // Colliders are optional
            if (collider is null)
                return;

            switch (collider.Type)
            {
                case "sphere":

                    if (!double.IsFinite(collider.Radius) ||
                        collider.Radius <= 0)
                    {
                        errors.Add(
                            $"{path}.radius must be finite and positive."
                        );
                    }

                    break;

                default:

                    errors.Add(
                        $"{path}.type '{collider.Type}' is unsupported."
                    );

                    break;
            }
        }

        private static void ValidatePlanes(
            List<PlaneConfiguration>? planes,
            List<string> errors
        )
        {
            if (planes is null)
            {
                errors.Add("environment.planes cannot be null.");
                return;
            }

            HashSet<string> ids = new(StringComparer.Ordinal);

            for (int i = 0; i < planes.Count; i++)
            {
                PlaneConfiguration? plane = planes[i];

                string path = $"environment.planes[{i}]";

                if (plane is null)
                {
                    errors.Add($"{path} cannot be null.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(plane.Id))
                {
                    errors.Add($"{path}.id is required.");
                }
                else if (!ids.Add(plane.Id))
                {
                    errors.Add(
                        $"{path}.id '{plane.Id}' is duplicated."
                    );
                }

                if (plane.Normal is null ||
                    plane.Normal.Length != 3 ||
                    plane.Normal.Any(x => !double.IsFinite(x)))
                {
                    errors.Add(
                        $"{path}.normal must contain three finite numbers."
                    );
                }
                else if (plane.Normal.All(x => x == 0))
                {
                    errors.Add(
                        $"{path}.normal cannot be a zero vector."
                    );
                }

                if (!double.IsFinite(plane.Offset))
                {
                    errors.Add($"{path}.offset must be finite.");
                }

                ValidateMaterial(
                    plane.Material,
                    $"{path}.material",
                    errors
                );

                ValidatePlaneAppearance(
                    plane.Appearance,
                    $"{path}.appearance",
                    errors
                );
            }

        }

        private static void ValidatePlaneAppearance(
            PlaneAppearanceConfiguration? appearance,
            string path,
            List<string> errors
        )
        {
            if (appearance is null)
            {
                errors.Add($"{path}: Cannot be null.");
                return;
            }

            ValidatePositive(
                appearance.Size,
                $"{path}.size",
                errors
            );

            if (!ValidateVector(
                appearance.Color,
                $"{path}.color",
                errors
            ))
                return;

            if (appearance.Color.Any(x => x < 0 || x > 1))
            {
                errors.Add(
                    $"{path}.color: Components must be between 0 and 1."
                );
            }
        }
    }
}
