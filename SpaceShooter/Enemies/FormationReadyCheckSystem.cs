// Decides when the formation is ready. It checks all the enemies, and once none of
// them is still Entering it sets WaveDirectorService.FormationReady, which lets the
// sway and the dives begin. It is a system because the question is about the whole
// group of enemies, not one enemy.

namespace SpaceShooter.Enemies
{
    public class FormationReadyCheckSystem : UpdateSystemBase
    {
        private readonly WaveDirectorService _waveDirector;
        private CachedEntityQuery<EnemyStateComponent>? _query;

        public FormationReadyCheckSystem(WaveDirectorService waveDirector)
        {
            _waveDirector = waveDirector;
        }

        public override void OnStart(IEntityWorld world)
        {
            _query = world.CreateCachedQuery<EnemyStateComponent>().WithTag("Enemy").Build();
        }

        public override void Update(IEntityWorld world, GameTime gameTime)
        {
            if (_waveDirector.FormationReady)
            {
                return; // already confirmed, nothing left to check
            }

            bool anyStillEntering = false;
            _query!.ForEach((entity, state) =>
            {
                if (state.State == EnemyState.Entering)
                {
                    anyStillEntering = true;
                }
            });

            if (!anyStillEntering)
            {
                _waveDirector.FormationReady = true;
            }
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
