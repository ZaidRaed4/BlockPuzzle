using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Components;

namespace BlockPuzzle.View
{
    public class SettingsView : MonoBehaviour
    {
        [SerializeField] private Button soundButton;
        [SerializeField] private LocalizeStringEvent soundText;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button languageButton;

        public event Action SoundClicked;
        public event Action<string> LanguageChanged;

        private void Awake()
        {
            soundButton.onClick.AddListener(OnSoundButton);
            closeButton.onClick.AddListener(Hide);
            languageButton.onClick.AddListener(OnLanguageButton);
        }

        public void Show(bool soundOn)
        {
            ShowSound(soundOn);
            gameObject.SetActive(true);
        }

        public void ShowSound(bool soundOn)
        {
            soundText.StringReference.TableEntryReference = soundOn ? "SOUND_ON" : "SOUND_OFF";
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void OnSoundButton()
        {
            SoundClicked?.Invoke();
        }

        private void OnLanguageButton()
        {
            var locales = LocalizationSettings.AvailableLocales.Locales;
            int next = (locales.IndexOf(LocalizationSettings.SelectedLocale) + 1) % locales.Count;
            LocalizationSettings.SelectedLocale = locales[next];
            LanguageChanged?.Invoke(locales[next].Identifier.Code);
        }

    }
}