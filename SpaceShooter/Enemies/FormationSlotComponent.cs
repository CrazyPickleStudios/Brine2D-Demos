// Stores an enemy's home position in the formation grid. It is a component because
// it is just data that two other pieces share: FormationBreathingSystem sways
// enemies around their slot, and EnemyDiveBehavior uses it as the place to return
// to after a dive.

namespace SpaceShooter.Enemies
{
    public class FormationSlotComponent : Component
    {
        public Vector2 SlotPosition;
    }
}
