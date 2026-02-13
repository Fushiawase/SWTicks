using System;
using System.Collections.Generic;
using System.Linq;
using Monsters;
using Monsters.Buffs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ActionTarget
{
    public class ActionOnUnitManager : MonoBehaviour
    {
        [SerializeField] internal MonsterFactionDisplay allies;
        [SerializeField] internal MonsterFactionDisplay enemies;

        [SerializeField] private TMP_Dropdown dropdown;

        [SerializeField] private Button singleTarget;
        [SerializeField] private Button aoeEnemies;
        [SerializeField] private Button aoeAllies;
        [SerializeField] private TMP_InputField intInput;
        [SerializeField] private TMP_InputField floatInput;
        [SerializeField] private TMP_Text selectATargetLabel;
        

        private StateMachine stateMachine = new();
        private EmptyState emptyState = new();
        private ActionTargetState actionTargetState;
        
        private void Awake()
        {
                actionTargetState = new ActionTargetState(this, selectATargetLabel);
                
                var actionConfigs = new Dictionary<string, ActionConfig>()
                {
                        {"Apply Speed Buff", new ActionConfig{ Action = md => md.AddBuff(new SpeedBuff(intInput.text.Equals("") ? 1 : int.Parse(intInput.text))), Aoe = true, IntInput = true, FloatInput = false}},
                        {"Strip Speed Buff", new ActionConfig{ Action = md => md.RemoveBuff(typeof(SpeedBuff)), Aoe = true}},
                        {"Apply Slow Debuff", new ActionConfig{ Action = md => md.AddBuff(new SlowDebuff(intInput.text.Equals("") ? 1 : int.Parse(intInput.text))), IntInput = true, Aoe = true}},
                        {"Cleanse Slow Debuff", new ActionConfig{ Action = md => md.RemoveBuff(typeof(SlowDebuff)), Aoe = true}},
                        {"Increase/Reduce Atb", new ActionConfig{ Action = md =>
                        {
                                if(floatInput.text.Equals("")) 
                                        return;
                                md.ModifyAtbRelative(float.Parse(floatInput.text));
                        }, FloatInput = true, Aoe = true}},
                        {"Remove Unit", new ActionConfig{ Action = md =>
                        {
                                allies.DeleteMonster(md);
                                enemies.DeleteMonster(md);
                        }, Aoe = true}}
                };
                singleTarget.onClick.AddListener(() => stateMachine.SetState(actionTargetState, actionConfigs[dropdown.options[dropdown.value].text].Action));
                aoeAllies.onClick.AddListener(() => allies.monsters.ToList().ForEach(md => actionConfigs[dropdown.options[dropdown.value].text].Action(md)));
                aoeEnemies.onClick.AddListener(() => enemies.monsters.ToList().ForEach(md => actionConfigs[dropdown.options[dropdown.value].text].Action(md)));

                stateMachine.SetState(emptyState); 
                stateMachine.AddTransition(actionTargetState, emptyState, () => Input.GetMouseButtonDown(0) || actionTargetState.noTargets);
                
                dropdown.options = actionConfigs.Keys.Select(k => new TMP_Dropdown.OptionData(k)).ToList();

                void OnDropDownValueChanged(int i)
                {
                        var actionConfig = actionConfigs[dropdown.options[i].text];
                        aoeAllies.gameObject.SetActive(actionConfig.Aoe);
                        aoeEnemies.gameObject.SetActive(actionConfig.Aoe);
                        intInput.gameObject.SetActive(actionConfig.IntInput);
                        floatInput.gameObject.SetActive(actionConfig.FloatInput);
                }
                
                dropdown.onValueChanged.AddListener(OnDropDownValueChanged);
                
                OnDropDownValueChanged(dropdown.value);
        }

        private void Update() => stateMachine.Tick();
        
        public struct ActionConfig
        {
                public Action<MonsterDisplay> Action;
                public bool Aoe;
                public bool IntInput;
                public bool FloatInput;
        }
    }
}