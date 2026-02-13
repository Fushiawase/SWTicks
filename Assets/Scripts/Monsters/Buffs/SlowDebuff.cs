using UnityEngine;

namespace Monsters.Buffs
{
    public class SlowDebuff : ABuff
    {
        public SlowDebuff(int turnsLeft) : base(turnsLeft){}
        
        public override float TransformSpeed(float totalSpeed, float acc, int speedBuffEffectArtifactIncrease) => acc - totalSpeed * 0.3f;
        
        public override void OnAdded(MonsterDisplay md)
        {
            md.slowDebuffImage.color = new Color(1f, 1f, 1f, 1f);
            md.slowDebuffPlusOneButton.gameObject.SetActive(true);
            md.slowDebuffIndicator.UpdateTurnsLeftIndicator(TurnsLeft);
            OnTurnsLeftChanged += md.slowDebuffIndicator.UpdateTurnsLeftIndicator;
        }

        public override void OnRemoved(MonsterDisplay md)
        {
            md.slowDebuffImage.color = new Color(1f, 1f, 1f, 0.3f);
            md.slowDebuffPlusOneButton.gameObject.SetActive(false);
            md.slowDebuffIndicator.UpdateTurnsLeftIndicator(0);
            OnTurnsLeftChanged -= md.slowDebuffIndicator.UpdateTurnsLeftIndicator;
        }
    }
}