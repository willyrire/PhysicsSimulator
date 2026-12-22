using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Engine.Simulation;

using RenderScene = PhysicsSimulator.Rendering.Scene.Scene;

namespace PhysicsSimulator.Simulation
{
    public sealed class SimulationController
    {
        private readonly Dictionary<string, SimulationObject>
            _objects = new(StringComparer.Ordinal);

        private double _accumulator;

        public double RenderScale { get; }

        private double _timeScale = 1.0;

        public PhysicsWorld World { get; }

        public RenderScene Scene { get; }

        public Time FixedTimeStep { get; }

        public bool IsPaused { get; private set; }

        public int MaxSubSteps { get; } = 256;

        public IReadOnlyCollection<SimulationObject> Objects
            => _objects.Values;

        public Time ElapsedTime => World.ElapsedTime;

        public double TimeScale
        {
            get => _timeScale;

            set
            {
                if (!double.IsFinite(value) || value <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value)
                    );
                }

                _timeScale = value;
            }
        }

        public int TrailSampleInterval { get; set; } = 16;

        private int _trailSampleCounter;

        public SimulationController(
            PhysicsWorld world,
            RenderScene scene,
            Time fixedTimeStep,
            double renderScale = 1.0
        )
        {
            ArgumentNullException.ThrowIfNull(world);
            ArgumentNullException.ThrowIfNull(scene);

            if (fixedTimeStep.Seconds <= 0)
                throw new ArgumentOutOfRangeException(nameof(fixedTimeStep));

            if (!double.IsFinite(renderScale) || renderScale <= 0)
                throw new ArgumentOutOfRangeException(nameof(renderScale));

            World = world;
            Scene = scene;
            FixedTimeStep = fixedTimeStep;
            RenderScale = renderScale;
        }

        public void AddObject(SimulationObject obj)
        {
            ArgumentNullException.ThrowIfNull(obj);

            if (_objects.ContainsKey(obj.Id))
            {
                throw new InvalidOperationException(
                    $"Object '{obj.Id}' already exists."
                );
            }

            if (Scene.Contains(obj.RenderObject.Id) ||
                World.Bodies.Contains(obj.Body))
            {
                throw new InvalidOperationException(
                    "Body or render object already registered."
                );
            }

            obj.Synchronize(RenderScale);
            obj.RecordTrail(RenderScale);

            World.AddBody(obj.Body);
            Scene.AddObject(obj.RenderObject);

            _objects.Add(obj.Id, obj);
        }

        public SimulationObject GetObject(string id)
        {
            return _objects[id];
        }

        public bool RemoveObject(string id)
        {
            if (!_objects.Remove(id, out var obj))
                return false;

            World.RemoveBody(obj.Body);
            Scene.RemoveObject(obj.RenderObject.Id);

            return true;
        }

        public void Clear()
        {
            foreach (SimulationObject obj in _objects.Values)
            {
                World.RemoveBody(obj.Body);
            }

            foreach (var obj in Scene.Objects.ToArray())
            {
                Scene.RemoveObject(obj.Id);
            }

            _objects.Clear();

            _accumulator = 0;
            _trailSampleCounter = 0;
        }

        public void Pause()
        {
            IsPaused = true;
        }

        public void Resume()
        {
            IsPaused = false;
        }

        public void TogglePause()
        {
            IsPaused = !IsPaused;
        }

        public void Update(double realDeltaTime)
        {
            if (!double.IsFinite(realDeltaTime) ||
                realDeltaTime < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(realDeltaTime)
                );
            }

            if (IsPaused)
                return;

            double step = FixedTimeStep.Seconds;

            double maxAccumulatedTime =
                step * MaxSubSteps;

            _accumulator = Math.Min(
                _accumulator + realDeltaTime * TimeScale,
                maxAccumulatedTime
            );

            int subSteps = 0;

            while (_accumulator >= step &&
                   subSteps < MaxSubSteps)
            {
                World.Step(FixedTimeStep);

                RecordTrails();

                _accumulator -= step;
                subSteps++;
            }

            Synchronize();
        }

        public void StepOnce()
        {
            World.Step(FixedTimeStep);

            RecordTrails();

            Synchronize();
        }

        public void Synchronize()
        {
            foreach (SimulationObject obj in _objects.Values)
            {
                obj.Synchronize(RenderScale);
            }
        }

        private void RecordTrails()
        {
            _trailSampleCounter++;

            if (_trailSampleCounter < TrailSampleInterval)
                return;

            _trailSampleCounter = 0;

            foreach (SimulationObject obj in _objects.Values)
            {
                obj.RecordTrail(RenderScale);
            }
        }
    }
}
