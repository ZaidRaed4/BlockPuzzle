using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlockPuzzle.View
{
    public class PauseView : MonoBehaviour
    {
        [SerializeField] private Button pauseButton;
        [SerializeField] private GameObject panel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button homeButton;

        public event Action RestartClicked;
        public event Action HomeClicked;

        private void Awake()
        {
            pauseButton.onClick.AddListener(Show);
            resumeButton.onClick.AddListener(Hide);
            restartButton.onClick.AddListener(OnRestartButton);
            homeButton.onClick.AddListener(OnHomeButton);
        }

        private void Show()
        {
            panel.SetActive(true);
        }

        public void Hide()
        {
            panel.SetActive(false);
        }

        private void OnRestartButton()
        {
            RestartClicked?.Invoke();
        }

        private void OnHomeButton()
        {
            HomeClicked?.Invoke();
        }
    }
}
