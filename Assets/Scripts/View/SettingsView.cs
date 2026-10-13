using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlockPuzzle.View
{
    public class SettingsView : MonoBehaviour
    {
        [SerializeField] private Button soundButton;
        [SerializeField] private TMP_Text soundLabel;
        [SerializeField] private Button closeButton;

        public event Action SoundClicked;

        private void Awake()
        {
            soundButton.onClick.AddListener(OnSoundButton);
            closeButton.onClick.AddListener(Hide);
        }

        public void Show(bool soundOn)
        {
            ShowSound(soundOn);
            gameObject.SetActive(true);
        }

        public void ShowSound(bool soundOn)
        {
            soundLabel.text = soundOn ? "SOUND: ON" : "SOUND: OFF";
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void OnSoundButton()
        {
            SoundClicked?.Invoke();
        }
    }
}