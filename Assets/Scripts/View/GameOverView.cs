using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlockPuzzle.View
{
    public class GameOverView : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreLabel;
        [SerializeField] private Button restartButton;

        public event Action RestartClicked;

        private void Awake()
        {
            restartButton.onClick.AddListener(OnRestartButton);
        }

        public void Show(int score)
        {
            scoreLabel.text = $"Score: {score}";
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void OnRestartButton()
        {
            RestartClicked?.Invoke();
        }
    }
}