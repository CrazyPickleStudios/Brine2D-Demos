// Gives the formation its side-to-side sway by placing every enemy that is in the
// Formation state at its slot plus a shared offset. That is one shared value
// applied to many entities, which suits a system. It reads WaveDirectorService
// (supplied by the DI container) to know when the formation is ready, and it
// exposes GetPredictedOffsetX so a diving enemy can aim for where its slot will be
// when the dive ends.

namespace SpaceShooter.Enemies
{
    public class FormationBreathingSystem : UpdateSystemBase
    {
        private readonly WaveDirectorService _waveDirector;
        private const float SwayAmplitude = 100f;
        private const float SwayFrequency = 0.125f;
        private const float RampInDuration = 2f;

        private CachedEntityQuery<EnemyStateComponent, FormationSlotComponent, TransformComponent>? _query;
        private float _time;
        private bool _wasReady;

        public float CurrentOffsetX { get; private set; }

        public FormationBreathingSystem(WaveDirectorService waveDirector)
        {
            _waveDirector = waveDirector;
        }

        public override void OnStart(IEntityWorld world)
        {
            _query = world.CreateCachedQuery<EnemyStateComponent, FormationSlotComponent, TransformComponent>().Build();
        }

        public float GetPredictedOffsetX(float aheadSeconds)
        {
            float futureTime = _time + aheadSeconds;
            float rampT = Math.Clamp(futureTime / RampInDuration, 0f, 1f);
            float amplitude = SwayAmplitude * rampT;
            return MathF.Sin(futureTime * SwayFrequency * MathF.PI * 2f) * amplitude;
        }

        public override void Update(IEntityWorld world, GameTime gameTime)
        {
            if (!_waveDirector.FormationReady)
            {
                _wasReady = false;
                return;
            }

            if (!_wasReady)
            {
                _time = 0f; // reset phase so the wave starts exactly at its zero-crossing
                _wasReady = true;
            }

            _time += (float)gameTime.DeltaTime;
            float rampT = Math.Clamp(_time / RampInDuration, 0f, 1f);
            float amplitude = SwayAmplitude * rampT; // eases the swing in instead of snapping to full amplitude
            CurrentOffsetX = MathF.Sin(_time * SwayFrequency * MathF.PI * 2f) * amplitude;

            _query!.ForEach((entity, state, slot, transform) =>
            {
                if (state.State != EnemyState.Formation)
                {
                    return;
                }

                transform.Position = new Vector2(slot.SlotPosition.X + CurrentOffsetX, slot.SlotPosition.Y);
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _query?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
