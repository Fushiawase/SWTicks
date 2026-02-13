using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Monsters
{
    public class TargetComponent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
    {
        public event Action<MonsterDisplay> OnMonsterDisplayClicked = delegate {  };

        [SerializeField] public MonsterDisplay md;
        [SerializeField] private Image topBorder;
        [SerializeField] private Image rightBorder;
        [SerializeField] private Image leftBorder;
        [SerializeField] private Image bottomBorder;

        private Color initialColor;

        private void Awake() => initialColor = topBorder.color;
        private void ChangeBordersColor(Color color) => topBorder.color = rightBorder.color = leftBorder.color = bottomBorder.color = color;

        public void OnPointerEnter(PointerEventData eventData) => ChangeBordersColor(Color.yellow);

        public void OnPointerExit(PointerEventData eventData) => ChangeBordersColor(initialColor);

        public void OnPointerDown(PointerEventData eventData) => OnMonsterDisplayClicked(md);
    }
}