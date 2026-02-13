using System;
using System.Collections.Generic;
using System.Linq;
using Monsters.Buffs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Monsters
{
    public class MonsterDisplay : MonoBehaviour
    {
        [SerializeField] private TMP_InputField baseSpeedInput;
        [SerializeField] private TMP_InputField bonusSpeedInput;
        [SerializeField] private Button bonusSpeedIncreaseButton;
        [SerializeField] private Button bonusSpeedDecreaseButton;
        [SerializeField] private TMP_InputField speedUpEffectArtifactBonus;
        [SerializeField] private Button speedBuffEffectArtifactIncreaseButton;
        [SerializeField] private Button speedBuffEffectArtifactDecreaseButton;
        [SerializeField] private Toggle swiftToggle;
        [SerializeField] private TMP_Text battleSpeedDisplay;
        [SerializeField] private TMP_Text atbDisplay;
        [SerializeField] private Button atbIncreaseOne;
        [SerializeField] private Button atbIncreaseTen;
        [SerializeField] private Button atbDecreaseOne;
        [SerializeField] private Button atbDecreaseTen;
        [SerializeField] private TMP_Text atbRateDisplay;
        [SerializeField] private TMP_Text playIndicator;
        [SerializeField] private Button deleteMonsterButton;
        [SerializeField] public Button speedBuffPlusOneButton;
        [SerializeField] public Button slowDebuffPlusOneButton;
        [SerializeField] public BuffIndicator speedBuffIndicator;
        [SerializeField] public BuffIndicator slowDebuffIndicator;
        [SerializeField] public TargetComponent TargetComponent;

        public Image speedBuffImage { get; private set; }
        public Image slowDebuffImage { get; private set; }

        private List<ABuff> buffs = new(); 

        private int BaseSpeed => baseSpeedInput.text.Equals("") ? 0 : int.Parse(baseSpeedInput.text);
        private int BonusSpeed => bonusSpeedInput.text.Equals("") ? 0 : int.Parse(bonusSpeedInput.text);
        private int SpeedUpEffectArtifactBonus => speedUpEffectArtifactBonus.text.Equals("") ? 0 : int.Parse(speedUpEffectArtifactBonus.text);

        public float atb { get; private set; }
        
        public float atbRate { get; private set; }
        private MonsterFactionDisplay factionDisplay;

        private bool disablePlayIndicatorPending = false;

        public void Initialize(MonsterFactionDisplay factionDisplay)
        {
            this.factionDisplay = factionDisplay;
            deleteMonsterButton.onClick.AddListener(() => factionDisplay.DeleteMonster(this));
            speedBuffImage = speedBuffIndicator.GetComponent<Image>();
            slowDebuffImage = slowDebuffIndicator.GetComponent<Image>();
            speedBuffImage.color = new Color(1f, 1f, 1f, 0.3f);
            slowDebuffImage.color = new Color(1f, 1f, 1f, 0.3f);

            speedBuffIndicator.GetComponent<Button>().onClick.AddListener(OnSpeedBuffButtonClicked);
            slowDebuffIndicator.GetComponent<Button>().onClick.AddListener(OnSlowDebuffButtonClicked);
            speedBuffPlusOneButton.onClick.AddListener(() => OnBuffPlusOneButtonClicked(typeof(SpeedBuff)));
            slowDebuffPlusOneButton.onClick.AddListener(() => OnBuffPlusOneButtonClicked(typeof(SlowDebuff)));
            
            baseSpeedInput.onValueChanged.AddListener(s => OnSpeedChanged());
            bonusSpeedInput.onValueChanged.AddListener(s => OnSpeedChanged());
            bonusSpeedIncreaseButton.onClick.AddListener(() => bonusSpeedInput.text = (BonusSpeed + 1).ToString());
            bonusSpeedDecreaseButton.onClick.AddListener(() => bonusSpeedInput.text = (BonusSpeed - 1).ToString());
            speedBuffEffectArtifactIncreaseButton.onClick.AddListener(() => speedUpEffectArtifactBonus.text = (SpeedUpEffectArtifactBonus + 1).ToString());
            speedBuffEffectArtifactDecreaseButton.onClick.AddListener(() => speedUpEffectArtifactBonus.text = (SpeedUpEffectArtifactBonus - 1).ToString());
            atbIncreaseOne.onClick.AddListener(() => ModifyAtbRelative(1));
            atbIncreaseTen.onClick.AddListener(() => ModifyAtbRelative(10));
            atbDecreaseOne.onClick.AddListener(() => ModifyAtbRelative(-1));
            atbDecreaseTen.onClick.AddListener(() => ModifyAtbRelative(-10));
            swiftToggle.onValueChanged.AddListener(_ => OnSpeedChanged());
            speedUpEffectArtifactBonus.onValueChanged.AddListener(_ => OnSpeedChanged());

            OnSpeedChanged();
            UpdateMonsterAtb(0f);
        }

        public void AddBuff(ABuff buff)
        {
            if(buff.TurnsLeft == 0)
                return;
            
            var appliedBuff = buffs.FirstOrDefault(b => b.GetType() == buff.GetType());
            if (appliedBuff != null)
            {
                appliedBuff.TurnsLeft = Mathf.Max(appliedBuff.TurnsLeft, buff.TurnsLeft);
                return;
            }

            buffs.Add(buff);
            buff.OnAdded(this);
            OnSpeedChanged();
        }

        public bool RemoveBuff(Type buffType)
        {
            var toRemove = buffs.FirstOrDefault(b => b.GetType() == buffType);
            return RemoveBuff(toRemove);
        }

        private bool RemoveBuff(ABuff buff)
        {
            if(!buffs.Remove(buff))
                return false;
            
            buff.OnRemoved(this);
            OnSpeedChanged();
            return true;
        }

        public void RemoveAllBuffs() => buffs.ToList().ForEach(b => RemoveBuff(b));

        private void OnSpeedChanged()
        {
            PreventSubZeroValues();

            var totalSpeed = BaseSpeed + BonusSpeed + BaseSpeed * factionDisplay.EnvModifier / 100f;
            if (swiftToggle.isOn)
            {
                var swiftBonus = BaseSpeed * 0.25f;
                totalSpeed -= Mathf.CeilToInt(swiftBonus) - swiftBonus;
            }
            var totalSpeedAccountingBuffs = buffs.Aggregate(totalSpeed, (acc, buff) => buff.TransformSpeed(totalSpeed, acc, SpeedUpEffectArtifactBonus));
            var battleSpeed = Mathf.CeilToInt(totalSpeedAccountingBuffs);
            battleSpeedDisplay.text = "Battle Speed: " + battleSpeed;
            atbRate = battleSpeed * 0.07f;
            atbRateDisplay.text = atbRate + " / tick";
        }

        private void PreventSubZeroValues(){
            if(baseSpeedInput.text.Equals("-") || BaseSpeed < 1)
                baseSpeedInput.text = "";

            if(bonusSpeedInput.text.Equals("-") || BonusSpeed < 1)
                bonusSpeedInput.text = "";

            if(speedUpEffectArtifactBonus.text.Equals("-") || SpeedUpEffectArtifactBonus < 1)
                speedUpEffectArtifactBonus.text = "";
        }

        public void OnSpeedChanged(string s) => OnSpeedChanged();

        public void Tick()
        {
            if (disablePlayIndicatorPending)
            {
                disablePlayIndicatorPending = false;
                playIndicator.gameObject.SetActive(false);
            }

            ModifyAtbRelative(atbRate);
        }

        public void ModifyAtbRelative(float amount) => UpdateMonsterAtb(atb + amount);

        private void UpdateMonsterAtb(float newAtb, bool updateDisplay = true)
        {
            atb = newAtb < 0f ? 0f : newAtb;
            if(updateDisplay)
                atbDisplay.text = "Atb : " + atb;
        }

        public void ResetAtb(bool updateDisplay = true)
        {
            UpdateMonsterAtb(0f, updateDisplay);
            if(updateDisplay)
                playIndicator.gameObject.SetActive(false);
        }

        public void Play()
        {
            disablePlayIndicatorPending = true;
            ResetAtb(false);
            playIndicator.gameObject.SetActive(true);
            
            buffs.ToList().ForEach(b =>
            {
                if(--b.TurnsLeft > 0)
                    return;

                RemoveBuff(b);
            });
        }

        private void OnSpeedBuffButtonClicked(){
            if(RemoveBuff(typeof(SpeedBuff)))
                return;

            AddBuff(new SpeedBuff(1));
        }

        private void OnSlowDebuffButtonClicked(){
            if(RemoveBuff(typeof(SlowDebuff)))
                return;

            AddBuff(new SlowDebuff(1));
        }

        private void OnBuffPlusOneButtonClicked(Type buffType){
            var buff = buffs.FirstOrDefault(b => b.GetType() == buffType);
            if(buff == null)
                return;

            buff.TurnsLeft++;
        }
    }
}