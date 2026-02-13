using System;

namespace Monsters.Buffs
{
    public abstract class ABuff
    {
        public event Action<int> OnTurnsLeftChanged = delegate { };

        public int TurnsLeft
        {
            get => _turnsLeft;
            set
            {
                _turnsLeft = value;
                OnTurnsLeftChanged(_turnsLeft);
            }
        }

        private int _turnsLeft;
        
        protected ABuff(int turnsLeft) => _turnsLeft = turnsLeft;

        public abstract float TransformSpeed(float totalSpeed, float acc, int speedBuffEffectArtifactIncrease);

        public abstract void OnAdded(MonsterDisplay md);

        public abstract void OnRemoved(MonsterDisplay md);
    }
}