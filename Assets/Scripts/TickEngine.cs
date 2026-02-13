using System;
using System.Linq;
using Monsters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TickEngine : MonoBehaviour
{
    [SerializeField] private TMP_Text tickNumberIndicator;
    [SerializeField] private Button singleTickButton;
    [SerializeField] private Button tickUntilPlayButton;
    [SerializeField] private Button restartFightButton;
    

    [SerializeField] private MonsterFactionDisplay alliesDisplay;
    [SerializeField] private MonsterFactionDisplay enemiesDisplay;
    private int tickNumber;

    private void Awake()
    {
        singleTickButton.onClick.AddListener(() => SingleTick());
        tickUntilPlayButton.onClick.AddListener(TickUntilPlay);
        restartFightButton.onClick.AddListener(() =>
        {
            tickNumberIndicator.text = "Tick " + (tickNumber = 0);
            alliesDisplay.monsters.ForEach(md =>
            {
                md.ResetAtb();
                md.RemoveAllBuffs();
            });
            enemiesDisplay.monsters.ForEach(md =>
            {
                md.ResetAtb();
                md.RemoveAllBuffs();
            });
        });
    }

    private bool SingleTick()
    {
        tickNumberIndicator.text = "Tick " + ++tickNumber;
        MonsterDisplay maxAtbMonster = null;
        
        
        alliesDisplay.monsters.Concat(enemiesDisplay.monsters).ToList().ForEach(md =>
        {
            md.Tick();
            if(maxAtbMonster != null && maxAtbMonster.atb >= md.atb)
                return;

            maxAtbMonster = md;
        });

        if (maxAtbMonster == null || maxAtbMonster.atb < 100f)
            return false;
        
        maxAtbMonster.Play();
        return true;
    }

    private void TickUntilPlay()
    {
        var allMonsters = alliesDisplay.monsters.Concat(enemiesDisplay.monsters).ToList();
        if (allMonsters.Count == 0 || !allMonsters.Any(m => m.atbRate > 0))
            return;
        
        while (!SingleTick()){}
    }
}