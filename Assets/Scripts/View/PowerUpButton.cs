using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlockPuzzle.View
{
    public class PowerUpButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text priceLabel;

        public event Action Clicked;

        private void Awake()
        {
            button.onClick.AddListener(OnButton);
        }

        public void ShowPrice(int price)
        {
            priceLabel.text = price.ToString();
        }

        private void OnButton()
        {
            Clicked?.Invoke();
        }
    }
}
