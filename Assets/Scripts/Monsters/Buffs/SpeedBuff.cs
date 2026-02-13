using UnityEngine;

namespace Monsters.Buffs
{
    public class SpeedBuff : ABuff
    {
        public SpeedBuff(int turnsLeft) : base(turnsLeft){}
        
        public override float TransformSpeed(float totalSpeed, float acc, int speedBuffEffectArtifactIncrease)
        {
            var finalSpeedIncreasePercent = Mathf.FloorToInt(30 * (1f + speedBuffEffectArtifactIncrease / 100f));
            
            return acc + totalSpeed * finalSpeedIncreasePercent / 100f;
        }


        public override void OnAdded(MonsterDisplay md)
        {
            md.speedBuffImage.color = new Color(1f, 1f, 1f, 1f);
            md.speedBuffPlusOneButton.gameObject.SetActive(true);
            md.speedBuffIndicator.UpdateTurnsLeftIndicator(TurnsLeft);
            OnTurnsLeftChanged += md.speedBuffIndicator.UpdateTurnsLeftIndicator;
        }

        public override void OnRemoved(MonsterDisplay md)
        {
            md.speedBuffImage.color = new Color(1f, 1f, 1f, 0.3f);
            md.speedBuffPlusOneButton.gameObject.SetActive(false);
            md.speedBuffIndicator.UpdateTurnsLeftIndicator(0);
            OnTurnsLeftChanged -= md.speedBuffIndicator.UpdateTurnsLeftIndicator;
        }
    }
}