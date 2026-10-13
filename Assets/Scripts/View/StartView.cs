using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlockPuzzle.View
{
    public class StartView : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;

        public event Action PlayClicked;
        public event Action SettingsClicked;

        private void Awake()
        {
            playButton.onClick.AddListener(OnPlayButton);
            settingsButton.onClick.AddListener(OnSettingsButton);
        }

        public void Show()
        {
            gameObject.SetActive(true);
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void OnPlayButton()
        {
            PlayClicked?.Invoke();
        }
        private void OnSettingsButton()
        {
            SettingsClicked?.Invoke();
        }
    }
}