// Limits how many enemies can dive at once. It is a service because the cap is
// shared state: every enemy asks here for permission to dive and says when it is
// done, which no single enemy could track on its own. It only counts. The enemies
// decide everything else.

namespace SpaceShooter.Enemies
{
    public class FormationManagerService
    {
        private const int MaxConcurrentDivers = 4;
        private int _currentDivers;

        public bool TryRequestDive()
        {
            if (_currentDivers >= MaxConcurrentDivers)
            {
                Console.WriteLine($"Dive blocked — at cap ({_currentDivers}/{MaxConcurrentDivers})");
                return false;
            }
            _currentDivers++;
            Console.WriteLine($"Dive granted — now {_currentDivers}/{MaxConcurrentDivers}");
            return true;
        }

        public void NotifyDiveComplete()
        {
            _currentDivers--;
            Console.WriteLine($"Dive released — now {_currentDivers}/{MaxConcurrentDivers}");
        }
    }
}
