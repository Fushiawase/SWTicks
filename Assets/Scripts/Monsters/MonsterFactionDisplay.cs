using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Monsters
{
    public class MonsterFactionDisplay : MonoBehaviour
    {
        public event Action OnMonsterAdded = delegate {  };
        
        [SerializeField] private MonsterDisplay monsterDisplayPrefab;
        [SerializeField] private TMP_InputField summonerSkillModifier;
        [SerializeField] private TMP_InputField speedLeaderModifier;
        [SerializeField] private Button addMonsterButton;

        [NonSerialized] public List<MonsterDisplay> monsters = new();
        public int SummonerSkillModifier => summonerSkillModifier.text.Equals("") ? 0 : int.Parse(summonerSkillModifier.text);
        public int SpeedLeaderModifier => speedLeaderModifier.text.Equals("") ? 0 : int.Parse(speedLeaderModifier.text);

        private void Awake()
        {
            addMonsterButton.onClick.AddListener(AddMonster);
            summonerSkillModifier.onValueChanged.AddListener(PreventSubZeroValues);
            speedLeaderModifier.onValueChanged.AddListener(PreventSubZeroValues);
        }

        private void AddMonster()
        {
            var display = Instantiate(monsterDisplayPrefab, transform);
            display.Initialize(this);
            summonerSkillModifier.onValueChanged.AddListener(display.OnSpeedChanged);
            speedLeaderModifier.onValueChanged.AddListener(display.OnSpeedChanged);
            monsters.Add(display);
            OnMonsterAdded();
            
            if(monsters.Count >= 5)
                addMonsterButton.gameObject.SetActive(false);
        }

        public void DeleteMonster(MonsterDisplay md)
        {
            if(!monsters.Contains(md))
                return;
            
            summonerSkillModifier.onValueChanged.RemoveListener(md.OnSpeedChanged);
            speedLeaderModifier.onValueChanged.RemoveListener(md.OnSpeedChanged);
            monsters.Remove(md);
            Destroy(md.gameObject);
            
            addMonsterButton.gameObject.SetActive(true);
        }

        private void PreventSubZeroValues(){
            if(summonerSkillModifier.text.Equals("-") || BaseSpeed < 1)
                summonerSkillModifier.text = "";

            if(speedLeaderModifier.text.Equals("-") || BonusSpeed < 1)
                speedLeaderModifier.text = "";
        }
    }
}