using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization.Components;

namespace BlockPuzzle.View
{
    public class GameOverView : MonoBehaviour
    {
        [SerializeField] private LocalizeStringEvent scoreText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button watchAdButton;

        public event Action RestartClicked;
        public event Action WatchAdClicked;

        private void Awake()
        {
            restartButton.onClick.AddListener(OnRestartButton);
            watchAdButton.onClick.AddListener(OnWatchAdButton);
        }

        public void Show(int score, bool canWatchAd)
        {
            scoreText.StringReference.Arguments = new object[] { score };
            scoreText.RefreshString();
            watchAdButton.gameObject.SetActive(canWatchAd);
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
        private void OnWatchAdButton()
        {
            WatchAdClicked?.Invoke();
        }
    }
}