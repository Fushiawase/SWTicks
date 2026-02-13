using System;
using System.Linq;
using Monsters;
using TMPro;

namespace ActionTarget
{
    public class ActionTargetState : IState
    {
        private ActionOnUnitManager atm;
        private TMP_Text selectATargetLabel;
        
        private Action<MonsterDisplay> action;
        public bool noTargets;
        public ActionTargetState(ActionOnUnitManager atm, TMP_Text selectATargetLabel)
        {
            this.atm = atm;
            this.selectATargetLabel = selectATargetLabel;
        }

        public void Tick(){}

        public void OnEnter(object data)
        {
            action = (Action<MonsterDisplay>) data;
            var targets = atm.allies.monsters.Concat(atm.enemies.monsters).ToList();
            if (targets.Count == 0)
            {
                noTargets = true;
                return;
            }
            
            targets.ForEach(t =>
            {
                t.TargetComponent.gameObject.SetActive(true);
                t.TargetComponent.OnMonsterDisplayClicked += action;
            });
            selectATargetLabel.gameObject.SetActive(true);
        }
        
        public void OnExit()
        {
            atm.allies.monsters.Concat(atm.enemies.monsters).ToList().ForEach(t =>
            {
                t.TargetComponent.gameObject.SetActive(false);
                t.TargetComponent.OnMonsterDisplayClicked -= action;
            });
            selectATargetLabel.gameObject.SetActive(false);

            action = null;
            noTargets = false;
        }
    }
}