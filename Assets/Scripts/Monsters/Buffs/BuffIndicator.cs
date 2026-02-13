using TMPro;
using UnityEngine;

namespace Monsters.Buffs
{
    public class BuffIndicator : MonoBehaviour
    {
        [SerializeField] private TMP_Text turnsLeftIndicator;

        public void UpdateTurnsLeftIndicator(int newValue) => turnsLeftIndicator.text = newValue == 0 ? "" : newValue.ToString();
    }
}